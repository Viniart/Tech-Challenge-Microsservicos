# Microservices Migration Plan

## Executive Summary
Migration from monolithic architecture to 3 microservices with separate databases, including NoSQL (MongoDB) for Order Service.

## Target Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                        API Gateway                           │
│                    (YARP / Ocelot)                          │
└─────────────────────────────────────────────────────────────┘
                           │
        ┌──────────────────┼──────────────────┐
        │                  │                  │
        ▼                  ▼                  ▼
┌──────────────┐   ┌──────────────┐   ┌──────────────┐
│Order Service │   │Product Svc   │   │Payment Svc   │
│              │   │              │   │              │
│  Port: 5001  │   │  Port: 5002  │   │  Port: 5003  │
└──────────────┘   └──────────────┘   └──────────────┘
        │                  │                  │
        ▼                  ▼                  ▼
┌──────────────┐   ┌──────────────┐   ┌──────────────┐
│   MongoDB    │   │ SQL Server   │   │ SQL Server   │
│   (NoSQL)    │   │ (Products)   │   │ (Payments)   │
└──────────────┘   └──────────────┘   └──────────────┘

        Message Broker (RabbitMQ)
        ───────────────────────────
        Events: OrderCreated, PaymentConfirmed,
                OrderStatusChanged, etc.
```

## Phase 1: Project Structure Setup ✓ (Starting)

### New Solution Structure
```
Tech-Challenge-Microservices/
├── src/
│   ├── Services/
│   │   ├── OrderService/
│   │   │   ├── OrderService.API/
│   │   │   ├── OrderService.Core/
│   │   │   └── OrderService.Infrastructure/
│   │   ├── ProductService/
│   │   │   ├── ProductService.API/
│   │   │   ├── ProductService.Core/
│   │   │   └── ProductService.Infrastructure/
│   │   └── PaymentService/
│   │       ├── PaymentService.API/
│   │       ├── PaymentService.Core/
│   │       └── PaymentService.Infrastructure/
│   ├── ApiGateway/
│   └── SharedKernel/
│       ├── Events/
│       ├── Messaging/
│       └── Common/
├── k8s/
│   ├── order-service/
│   ├── product-service/
│   ├── payment-service/
│   ├── api-gateway/
│   ├── mongodb/
│   ├── rabbitmq/
│   └── databases/
├── docker-compose.yml
└── docker-compose.override.yml
```

## Phase 2: Service Implementation

### 2.1 Order Service (MongoDB - NoSQL)

**Bounded Context:**
- Order lifecycle management
- Order status transitions
- Order queue/display

**MongoDB Collections:**
```javascript
// orders collection
{
  "_id": "guid",
  "orderNumber": 1001,
  "customerId": "guid",
  "customerSnapshot": {
    "name": "João Silva",
    "cpf": "12345678900"
  },
  "items": [
    {
      "productId": "guid",
      "productSnapshot": {
        "name": "Hambúrguer",
        "price": 25.00,
        "category": "Lanche"
      },
      "quantity": 2,
      "observation": "Sem cebola",
      "subtotal": 50.00
    }
  ],
  "status": "EmPreparacao",
  "totalAmount": 50.00,
  "createdAt": "ISODate",
  "updatedAt": "ISODate",
  "statusHistory": [
    { "status": "Recebido", "timestamp": "ISODate" },
    { "status": "AguardandoPagamento", "timestamp": "ISODate" },
    { "status": "EmPreparacao", "timestamp": "ISODate" }
  ]
}
```

**API Endpoints:**
- GET /api/v1/orders
- GET /api/v1/orders/{id}
- POST /api/v1/orders
- PUT /api/v1/orders/{id}/status
- POST /api/v1/orders/{id}/start-preparation
- POST /api/v1/orders/{id}/finish-preparation
- POST /api/v1/orders/{id}/deliver

**Dependencies:**
- MongoDB.Driver (2.24.0)
- MassTransit.RabbitMQ (8.x)
- Polly (for resilience)

**Events Published:**
- OrderCreatedEvent
- OrderStatusChangedEvent
- OrderReadyEvent

**Events Consumed:**
- PaymentConfirmedEvent
- PaymentFailedEvent

---

### 2.2 Product Service (SQL Server)

**Bounded Context:**
- Product catalog management
- Category management
- Pricing

**Database Schema:**
```sql
CREATE TABLE Products (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Category INT NOT NULL, -- Enum
    ImageUrl NVARCHAR(500),
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2
);

CREATE INDEX IX_Products_Category ON Products(Category);
CREATE INDEX IX_Products_IsActive ON Products(IsActive);
```

**API Endpoints:**
- GET /api/v1/products
- GET /api/v1/products/{id}
- GET /api/v1/products/by-category/{category}
- POST /api/v1/products
- PUT /api/v1/products/{id}
- DELETE /api/v1/products/{id}

**Dependencies:**
- Microsoft.EntityFrameworkCore.SqlServer (9.0.5)
- Redis (for caching)

**Events Published:**
- ProductCreatedEvent
- ProductUpdatedEvent
- ProductDeletedEvent

---

### 2.3 Payment Service (SQL Server)

**Bounded Context:**
- Payment processing
- Customer management
- Billing records
- Mercado Pago integration

**Database Schema:**
```sql
CREATE TABLE Customers (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Email NVARCHAR(200),
    CPF NVARCHAR(11) UNIQUE,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE()
);

CREATE TABLE Payments (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    OrderId UNIQUEIDENTIFIER NOT NULL,
    CustomerId UNIQUEIDENTIFIER NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    QrCode NVARCHAR(MAX),
    Status INT NOT NULL, -- Enum: Pending, Approved, Rejected
    ExternalPaymentId NVARCHAR(100),
    PaymentDate DATETIME2,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2,
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
);

CREATE TABLE WebhookEvents (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    PaymentId UNIQUEIDENTIFIER,
    EventType NVARCHAR(100),
    Payload NVARCHAR(MAX),
    ProcessedAt DATETIME2,
    IsProcessed BIT DEFAULT 0,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE()
);

CREATE INDEX IX_Payments_OrderId ON Payments(OrderId);
CREATE INDEX IX_Payments_Status ON Payments(Status);
CREATE INDEX IX_WebhookEvents_IsProcessed ON WebhookEvents(IsProcessed);
```

**API Endpoints:**
- POST /api/v1/payments/generate-qrcode
- GET /api/v1/payments/{id}
- GET /api/v1/payments/by-order/{orderId}
- POST /api/v1/webhooks/mercadopago
- POST /api/v1/customers
- GET /api/v1/customers/{cpf}

**Dependencies:**
- Microsoft.EntityFrameworkCore.SqlServer (9.0.5)
- MassTransit.RabbitMQ (8.x)

**Events Published:**
- PaymentConfirmedEvent
- PaymentFailedEvent
- CustomerRegisteredEvent

**Events Consumed:**
- OrderCreatedEvent (to create payment record)

---

## Phase 3: Shared Kernel & Messaging

### 3.1 SharedKernel Project

**Contracts (Events):**
```csharp
// OrderCreatedEvent.cs
public record OrderCreatedEvent(
    Guid OrderId,
    Guid CustomerId,
    decimal TotalAmount,
    DateTime CreatedAt
);

// PaymentConfirmedEvent.cs
public record PaymentConfirmedEvent(
    Guid PaymentId,
    Guid OrderId,
    DateTime ConfirmedAt
);

// OrderStatusChangedEvent.cs
public record OrderStatusChangedEvent(
    Guid OrderId,
    string OldStatus,
    string NewStatus,
    DateTime ChangedAt
);
```

### 3.2 Message Broker Setup (RabbitMQ)

**Exchanges & Queues:**
```
orders.exchange (topic)
  ├─ orders.created → order-service-queue
  ├─ orders.statuschanged → notification-queue
  └─ orders.ready → kitchen-display-queue

payments.exchange (topic)
  ├─ payments.confirmed → order-service-queue
  └─ payments.failed → order-service-queue

products.exchange (topic)
  └─ products.updated → cache-invalidation-queue
```

---

## Phase 4: API Gateway

### 4.1 YARP Configuration

```json
{
  "ReverseProxy": {
    "Routes": {
      "orders-route": {
        "ClusterId": "order-service",
        "Match": {
          "Path": "/api/orders/{**catch-all}"
        }
      },
      "products-route": {
        "ClusterId": "product-service",
        "Match": {
          "Path": "/api/products/{**catch-all}"
        }
      },
      "payments-route": {
        "ClusterId": "payment-service",
        "Match": {
          "Path": "/api/payments/{**catch-all}"
        }
      }
    },
    "Clusters": {
      "order-service": {
        "Destinations": {
          "destination1": {
            "Address": "http://order-service:5001"
          }
        }
      },
      "product-service": {
        "Destinations": {
          "destination1": {
            "Address": "http://product-service:5002"
          }
        }
      },
      "payment-service": {
        "Destinations": {
          "destination1": {
            "Address": "http://payment-service:5003"
          }
        }
      }
    }
  }
}
```

---

## Phase 5: Data Migration Strategy

### 5.1 Migration Scripts

**Step 1: Export existing data**
```sql
-- Export Products
SELECT * FROM Products INTO OUTFILE 'products.csv';

-- Export Customers
SELECT * FROM Clientes INTO OUTFILE 'customers.csv';

-- Export Orders & Items
SELECT * FROM Pedidos INTO OUTFILE 'orders.csv';
SELECT * FROM ItensPedido INTO OUTFILE 'order_items.csv';

-- Export Payments
SELECT * FROM Cobrancas INTO OUTFILE 'payments.csv';
```

**Step 2: Import to new databases**
- Product Service: Direct SQL import
- Payment Service: Direct SQL import
- Order Service: MongoDB import with denormalization

**Step 3: Dual-write period**
- Write to both old and new databases
- Compare data consistency
- Validate business logic

**Step 4: Cutover**
- Route all traffic to new services
- Keep old system as backup (1 week)
- Decommission old monolith

---

## Phase 6: Kubernetes Deployment

### 6.1 New Kubernetes Resources

**Namespaces:**
- `tech-challenge-microservices`

**Services to Deploy:**
1. MongoDB StatefulSet
2. RabbitMQ StatefulSet
3. SQL Server StatefulSets (2 instances)
4. Order Service Deployment + HPA
5. Product Service Deployment + HPA
6. Payment Service Deployment + HPA
7. API Gateway Deployment

**Resource Requirements:**
```yaml
Order Service:
  replicas: 2-10 (HPA)
  cpu: 250m-500m
  memory: 256Mi-512Mi

Product Service:
  replicas: 2-8 (HPA)
  cpu: 200m-400m
  memory: 128Mi-256Mi

Payment Service:
  replicas: 2-6 (HPA)
  cpu: 250m-500m
  memory: 256Mi-512Mi
```

---

## Phase 7: Observability & Monitoring

### 7.1 Distributed Tracing
- OpenTelemetry integration
- Jaeger for trace visualization
- Correlation IDs across services

### 7.2 Metrics
- Prometheus for metrics collection
- Grafana dashboards
- Key metrics:
  - Request latency (p50, p95, p99)
  - Error rates
  - Order creation rate
  - Payment success rate

### 7.3 Logging
- Structured logging (Serilog)
- Centralized logging (ELK stack or Seq)
- Correlation across services

---

## Phase 8: Testing Strategy

### 8.1 Unit Tests
- Each service maintains >80% coverage
- Domain logic thoroughly tested

### 8.2 Integration Tests
- Database integration tests
- Message broker integration tests
- External API mocks (Mercado Pago)

### 8.3 Contract Tests
- Pact for consumer-driven contracts
- Event schema validation

### 8.4 E2E Tests
- Full order flow: Create → Pay → Prepare → Deliver
- Failure scenarios: Payment failure, service timeouts

---

## Rollback Plan

### If Migration Fails:
1. Route traffic back to old monolith via Gateway
2. Stop new services
3. Restore database backups if needed
4. Investigate issues
5. Fix and retry

### Success Criteria:
- All orders processed successfully
- < 1% error rate
- P95 latency < 500ms
- Payment success rate > 99%
- Zero data loss

---

## Timeline

| Phase | Duration | Status |
|-------|----------|--------|
| 1. Project Setup | 1 day | In Progress |
| 2. Service Implementation | 5 days | Pending |
| 3. Messaging Setup | 2 days | Pending |
| 4. API Gateway | 1 day | Pending |
| 5. Data Migration | 3 days | Pending |
| 6. K8s Deployment | 2 days | Pending |
| 7. Observability | 2 days | Pending |
| 8. Testing | 3 days | Pending |
| **Total** | **~3 weeks** | |

---

## Next Steps

1. ✓ Create migration plan document
2. → Create new solution structure
3. → Implement Order Service with MongoDB
4. → Implement Product Service
5. → Implement Payment Service
6. → Set up RabbitMQ and messaging
7. → Create API Gateway
8. → Update Kubernetes manifests
9. → Create migration scripts
10. → Execute migration

---

**Last Updated:** 2026-01-13
**Author:** Migration Team
**Status:** Phase 1 - In Progress
