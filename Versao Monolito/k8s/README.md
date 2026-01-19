


Addon pra HPA funcionar
minikube addons enable metrics-server

kubectl apply -f k8s/

Demora um pouco (1-2min aproximadamente) para subir tudo devido ao banco
kubectl get pods -n techchallenge

kubectl describe pod db-sqlserver-0 -n techchallenge

Testes locais!
kubectl port-forward deployment/api-deployment 8081:8080 -n techchallenge
kubectl port-forward deployment/mercadopago-api-deployment 8082:8080 -n techchallenge

kubectl describe service api-service -n techchallenge

kubectl delete -f k8s/