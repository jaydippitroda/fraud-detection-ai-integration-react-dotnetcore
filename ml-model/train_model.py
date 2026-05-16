import pandas as pd
from sklearn.ensemble import RandomForestClassifier
import joblib


data  = pd.DataFrame({
    "amount": [1000, 5000, 200, 7000,150,  9000, 15000, 20000],
    "hour":[10,2,14,1,11,3,8,7],
    "location_risk": [1,5,1,5,2,5,2,5],
    "is_fraud": [0,1,0,0,1,1,0, 1]
})

X = data[['amount', 'hour', 'location_risk']]
y = data['is_fraud']


model = RandomForestClassifier()
model.fit(X, y)

joblib.dump(model, 'fraud_model.pkl')

print('model has been saved successfully')
