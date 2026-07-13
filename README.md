# SymCheck – Educational Web Application for Medical Symptom Analysis

## Overview

SymCheck is an educational web application developed as part of a Master's dissertation. The application aims to help users better understand the relationship between symptoms and possible medical conditions by providing an intuitive and transparent symptom analysis.

Unlike many existing symptom checkers that only present possible diseases, SymCheck focuses on explaining the prediction by displaying the compatibility score, matched symptoms, missing symptoms, urgency level, and visual charts.

**The application is intended for educational purposes only and does not replace professional medical advice or diagnosis.**

---

## Main Features

- Secure user authentication using Firebase Authentication
- Quick symptom analysis
- Interactive consultation with follow-up questions
- Compatibility score calculation
- Top 3 predicted diseases
- Matched and missing symptoms explanation
- Medical urgency estimation
- Disease information library
- Prediction history
- PDF report generation
- Interactive charts based on prediction history

---

## Technologies

### Frontend
- Angular
- Ionic

### Backend
- ASP.NET Core Web API

### Prediction Service
- Python
- FastAPI

### Database
- Firebase Firestore

### Authentication
- Firebase Authentication

### PDF Generation
- QuestPDF

---

## Application Architecture

The application follows a modular architecture.

- The **Angular + Ionic** frontend provides the user interface.
- **ASP.NET Core** manages the application logic and acts as the communication layer.
- **Firebase Firestore** stores user data, consultation history, and saved predictions.
- The prediction model is implemented in **Python** and exposed through **FastAPI** as a REST API.

---

## Prediction Model

The prediction model was developed in Python using a custom symptom-matching algorithm.

For each disease, the model compares the symptoms selected by the user with the symptoms associated with that disease and calculates a compatibility score.

The score is based on:
- symptom matching
- number of common symptoms
- symptom severity

The application also generates:
- compatibility percentage
- matched symptoms
- missing symptoms
- follow-up questions
- medical urgency level

---

## Prediction Workflow

1. The user selects at least three symptoms.
2. The frontend sends the request to the ASP.NET Core API.
3. ASP.NET Core forwards the request to the Python FastAPI service.
4. The prediction model analyzes the symptoms.
5. The three diseases with the highest compatibility scores are returned.
6. The results are displayed together with explanations, charts, urgency level, and additional questions.

---

## Project Structure

```
SymCheck
│
├── symcheck.client      # Angular & Ionic frontend
├── SymCheck.Server      # ASP.NET Core Web API
├── Python               # FastAPI prediction service
└── README.md
```

---

## Future Improvements

Possible future developments include:
- integration of more advanced artificial intelligence models;
- use of larger and more comprehensive medical datasets;
- improved prediction accuracy;
- support for additional medical conditions and symptoms.

---

## Disclaimer

SymCheck is an educational web application designed to help users better understand the relationship between symptoms and possible medical conditions.

The results provided by the application are informative and should not be considered a medical diagnosis. Users are encouraged to consult a qualified healthcare professional for medical advice.

---
