from fastapi import FastAPI
from pydantic import BaseModel
import joblib
import numpy as np


app = FastAPI()


model = joblib.load('../ml-model/fraud_model.pkl')


class Transaction(BaseModel):
    amount: float
    hour: int
    location_risk: int
    
    
@app.post('/predict')
def predict(transaction: Transaction):
    data = np.array([
        transaction.amount,
        transaction.hour,
        transaction.location_risk
    ]).reshape(1, -1)
    
    prediction = model.predict(data)[0]
    probability = model.predict_proba(data)[0][1]
    
    return {
        "isFraud":  bool(prediction),
        "fraudProbability": float(probability)
    }