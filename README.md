# Fraud Detection App

Full-stack AI-powered fraud detection system built with:

- **React** → Frontend UI
- **.NET Minimal API** → API Gateway
- **Python FastAPI** → ML prediction service
- **Scikit-learn** → Fraud detection model

---

# Project Structure

```text
FRAUD-DETECTION-APP/
│
├── fraud-detection-ui/
│   ├── src/
│   ├── public/
│   └── package.json
│
├── FraudGatewayApi/
│   └── Program.cs
│
├── ml-model/
│   ├── fraud_model.pkl
│   └── train_model.py
│
├── Python-FastApi/
│   └── fraud_detection_api.py
│
└── README.md
```

---

# Architecture

```text
React UI
   ↓
.NET Minimal API (Gateway)
   ↓
Python FastAPI (AI Service)
   ↓
Fraud Detection Model (.pkl)
```

---

# Setup Guide

## 1. Train ML Model

Navigate to:

```bash
cd ml-model
```

Install dependencies:

```bash
pip install scikit-learn pandas numpy joblib
```

Train model:

```bash
python train_model.py
```

This generates:

```text
fraud_model.pkl
```

---

## 2. Run Python FastAPI

Navigate:

```bash
cd Python-FastApi
```

Install dependencies:

```bash
pip install fastapi uvicorn
```

Run:

```bash
uvicorn fraud_detection_api:app --reload --port 8000
```

Open Swagger:

```text
http://localhost:8000/docs
```

---

## 3. Run .NET Gateway API

Navigate:

```bash
cd FraudGatewayApi
```

Restore:

```bash
dotnet restore
```

Run:

```bash
dotnet run
```

Swagger:

```text
https://localhost:xxxx/swagger
```

---

## 4. Run React UI

Navigate:

```bash
cd fraud-detection-ui
```

Install:

```bash
npm install
```

Run:

```bash
npm start
```

Open:

```text
http://localhost:3000
```

---

# API Flow

## React → .NET

POST:

```text
/api/fraud-check
```

Payload:

```json
{
  "amount": 9000,
  "hour": 2,
  "locationRisk": 5
}
```

---

## .NET → FastAPI

POST:

```text
http://localhost:8000/predict
```

Payload:

```json
{
  "amount": 9000,
  "hour": 2,
  "location_risk": 5
}
```

---

## FastAPI Response

```json
{
  "isFraud": true,
  "fraudProbability": 0.96
}
```

---

# Common Issues

## FastAPI import error

Wrong:

```bash
uvicorn fraud-detection-api:app --reload
```

Correct:

```bash
uvicorn fraud_detection_api:app --reload
```

Python filenames cannot contain `-`.

---

## 422 Unprocessable Entity

Ensure .NET sends:

```json
{
  "location_risk": 5
}
```

Use:

```csharp
JsonNamingPolicy.SnakeCaseLower
```

and property:

```csharp
LocationRisk
```

---

## Model file not found

In `fraud_detection_api.py`, use:

```python
from pathlib import Path
import joblib

BASE_DIR = Path(__file__).resolve().parent.parent
MODEL_PATH = BASE_DIR / "ml-model" / "fraud_model.pkl"

model = joblib.load(MODEL_PATH)
```

This ensures Python can find the model.

---

# Tech Stack

- React
- Axios
- ASP.NET Core Minimal API
- Swagger
- Python FastAPI
- Scikit-learn
- Joblib

---

# Future Enhancements

- Redis caching
- SQL database logging
- SignalR real-time alerts
- Docker
- Kubernetes
- Kafka
- XGBoost model

---

# License

MIT
