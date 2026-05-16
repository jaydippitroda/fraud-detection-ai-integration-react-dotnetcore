# Fraud Detection AI System

A full-stack fraud detection application using:

- **Python + FastAPI** → AI/ML fraud prediction service
- **.NET Minimal API** → Backend gateway/API orchestration
- **React** → Frontend UI
- **Scikit-learn** → Machine learning model

---

# Architecture

```text
React App
   ↓
.NET Minimal API
   ↓
Python FastAPI AI Service
   ↓
Fraud Detection ML Model
```

---

# Features

- Predict whether a transaction is fraudulent
- Probability score for fraud
- React UI for transaction input
- .NET API gateway
- Python ML microservice
- Swagger support
- Easy to extend with Redis/Kafka/SignalR

---

# Project Structure

```text
fraud-detection/
│
├── fraud-detection-api/         # .NET Minimal API
│
├── fraud-detection-ai/          # Python FastAPI service
│   ├── app.py
│   ├── train_model.py
│   └── fraud_model.pkl
│
└── fraud-detection-ui/          # React frontend
```

---

# 1. Python AI Service Setup

## Navigate

```bash
cd fraud-detection-ai
```

## Install dependencies

```bash
pip install fastapi uvicorn scikit-learn pandas numpy joblib
```

## Train model

```bash
python train_model.py
```

This creates:

```text
fraud_model.pkl
```

## Run FastAPI

```bash
uvicorn app:app --reload --port 8000
```

Open:

```text
http://localhost:8000/docs
```

---

# 2. .NET Minimal API Setup

## Navigate

```bash
cd fraud-detection-api
```

## Restore packages

```bash
dotnet restore
```

## Run API

```bash
dotnet run
```

Swagger:

```text
https://localhost:xxxx/swagger
```

---

# 3. React App Setup

## Navigate

```bash
cd fraud-detection-ui
```

## Install packages

```bash
npm install
```

## Run

```bash
npm start
```

Open:

```text
http://localhost:3000
```

---

# API Flow

### React → .NET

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

### .NET → Python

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

### Python Response

```json
{
  "isFraud": true,
  "fraudProbability": 0.96
}
```

---

# Sample Test

Input:

```text
Amount: 9000
Hour: 2
Location Risk: 5
```

Output:

```text
Fraud: YES
Probability: 96%
```

---

# Important Notes

## Python file naming

Use:

```text
app.py
```

Do NOT use:

```text
fraud-detection-api.py
```

Hyphens are invalid for Python imports.

---

## C# snake_case conversion

Minimal API uses:

```csharp
JsonNamingPolicy.SnakeCaseLower
```

This converts:

```text
LocationRisk → location_risk
```

required by FastAPI.

---

# Tech Stack

- Python
- FastAPI
- Scikit-learn
- .NET 10 Minimal API
- React
- Axios
- Swagger/OpenAPI

---

# Future Improvements

- Redis caching
- SQL persistence
- SignalR live alerts
- Docker containers
- Kubernetes deployment
- Kafka event streaming
- Advanced ML models (XGBoost)

---

# License

MIT
