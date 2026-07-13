import json
import numpy as np
import joblib
from collections import defaultdict

# ================= LOAD =================

with open("../Data/diseases_symptoms_EN.json", encoding="utf-8") as f:
    data_clean = json.load(f)

with open("../Data/diseases_symptoms_from_csv.json", encoding="utf-8") as f:
    data_csv = json.load(f)

def normalize(t):
    return t.strip().lower()

# ================= FREQUENCY MAP =================
# [boala][simptom] = probabilitate (din primele 10 entries per boala)

freq_map = defaultdict(lambda: defaultdict(int))
disease_count = defaultdict(int)

for entry in data_csv:
    disease = normalize(entry["disease"])
    if disease_count[disease] >= 10:
        continue
    disease_count[disease] += 1
    for s in entry["symptoms"]:
        freq_map[disease][normalize(s)] += 1

# ================= BUILD VOCAB =================

symptoms = set()
for d in data_clean:
    for s in d["symptoms"]:
        symptoms.add(normalize(s))

symptoms = sorted(symptoms)
index = {s: i for i, s in enumerate(symptoms)}

# ================= BUILD DISEASE VECTORS =================

disease_vectors = {}

for d in data_clean:
    name = normalize(d["disease"])
    vec = np.zeros(len(symptoms))
    total = disease_count[name] if disease_count[name] > 0 else 1

    for s in d["symptoms"]:
        s_norm = normalize(s)
        if s_norm in index:
            prob = freq_map[name][s_norm] / total
            vec[index[s_norm]] = prob if prob > 0 else 0.5

    disease_vectors[name] = vec

# ================= SAVE =================

joblib.dump(symptoms, "symptoms.pkl")
joblib.dump(disease_vectors, "disease_vectors.pkl")

print(f"✅ Done! {len(symptoms)} simptome, {len(disease_vectors)} boli")