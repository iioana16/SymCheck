from fastapi import FastAPI
from pydantic import BaseModel
from typing import List
import numpy as np
import joblib

app = FastAPI(title="Medical AI FINAL")

# ================= LOAD =================

symptoms = joblib.load("symptoms.pkl")
disease_vectors = joblib.load("disease_vectors.pkl")

index = {s: i for i, s in enumerate(symptoms)}

# ================= NORMALIZE =================

def normalize(t: str):
    return t.strip().lower()

# ================= INPUT =================

class Symptom(BaseModel):
    name: str
    severity: int = 2

class Request(BaseModel):
    symptoms: List[Symptom]

# ================= VECTOR =================

def build_vector(user_symptoms):
    vec = np.zeros(len(symptoms))
    for s in user_symptoms:
        name = normalize(s.name)
        if name in index:
            vec[index[name]] = s.severity / 3
    return vec

# ================= SCORING =================

def score_disease(user_vec, disease_vec):
    user_idx = user_vec > 0
    disease_idx = disease_vec > 0

    overlap = int(np.sum(user_idx & disease_idx))
    if overlap == 0:
        return 0.0

    precision = overlap / np.sum(user_idx)   # 1.0 vs 0.75
    recall    = overlap / np.sum(disease_idx) # 0.235 vs 0.5

    prob_bonus = float(np.sum(
        user_vec[user_idx & disease_idx] * disease_vec[user_idx & disease_idx]
    )) / overlap

    # precision 60% + overlap absolut 25% + prob 15%
    # recall intentionat exclus — penalizeaza boli cu multe simptome
    overlap_norm = overlap / np.sum(user_idx)  # cate din simptomele tale au matched

    score = (precision * 0.60 + overlap_norm * 0.25 + prob_bonus * 0.15) * 100

    return round(score, 2)

# ================= EXPLANATION =================

def explain(user_vec, disease_vec):
    matched = []
    missing = []

    for i in range(len(symptoms)):
        if user_vec[i] > 0 and disease_vec[i] > 0:
            matched.append(symptoms[i])
        if disease_vec[i] > 0 and user_vec[i] == 0:
            missing.append(symptoms[i])

    return {
        "matchedSymptoms": matched,
        "missingSymptoms": missing[:5]
    }

# ================= URGENCY =================

CRITICAL_SYMPTOMS = {
    "chest pain",
    "shortness of breath",
    "loss of consciousness",
    "paralysis",
    "severe chest pain",
    "breathlessness"
}

def compute_risk(user_symptoms):
    names = {normalize(s.name) for s in user_symptoms}

    if any(s in CRITICAL_SYMPTOMS for s in names):
        return {
            "level": "emergency",
            "message": "🚨 It is recommended to seek immediate medical attention!"
        }

    if len(names) >= 4:
        return {
            "level": "medium",
            "message": "⚠️ It is recommended to consult a doctor."
        }

    return {
        "level": "low",
        "message": "Symptoms appear mild, but monitor condition."
    }

# ================= FOLLOW-UP =================

def generate_follow_up(user_vec, top_diseases):
    candidate = {}
    user_idx = set(np.where(user_vec > 0)[0])

    for d in top_diseases:
        vec = disease_vectors.get(d)
        if vec is None:
            continue
        for i, v in enumerate(vec):
            if v > 0 and i not in user_idx:
                sym = symptoms[i]
                candidate[sym] = candidate.get(sym, 0) + float(v)

    sorted_q = sorted(candidate.items(), key=lambda x: -x[1])

    return [
        {"symptom": sym, "weight": round(score, 3)}
        for sym, score in sorted_q[:6]
    ]

# ================= API =================

@app.post("/predict")
def predict(req: Request):
    user_vec = build_vector(req.symptoms)

    results = []

    for disease, vec in disease_vectors.items():
        score = score_disease(user_vec, vec)
        explanation = explain(user_vec, vec)
        results.append({
            "disease": disease.title(),
            "confidence": score,
            "explanation": explanation
        })

    results = sorted(results, key=lambda x: -x["confidence"])

    top3 = results[:3]
    max_conf = top3[0]["confidence"] if top3 else 0
    top_names = [r["disease"].lower() for r in top3]

    if max_conf < 5:
        return {
            "predictions": [],
            "message": "No strong match found. Please add more symptoms or consult a medical professional.",
            "urgency": compute_risk(req.symptoms),
            "followUpQuestions": generate_follow_up(user_vec, [])
        }

    return {
        "predictions": top3,
        "urgency": compute_risk(req.symptoms),
        "followUpQuestions": generate_follow_up(user_vec, top_names)
    }

# ================= RUN =================

if __name__ == "__main__":
    import uvicorn
    uvicorn.run("medical_api_final:app", host="127.0.0.1", port=8001, reload=True)