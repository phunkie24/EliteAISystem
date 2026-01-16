# Elite AI Systems - Complete Platform

## 🚀 Production-Ready AI Engineering Platform

A modern, scalable platform for teaching Data Engineering, ML Engineering, Generative AI, and Agentic AI systems.

### 🏗️ Architecture

**Tech Stack:**
- **Backend:** ASP.NET Core 10.0 (C#)
- **Frontend:** Razor Pages MVC + Modern CSS
- **Architecture:** Microservices with MVC Pattern
- **API Gateway:** YARP
- **Databases:** SQL Server, Redis
- **Message Queue:** RabbitMQ
- **Container Orchestration:** Kubernetes (AKS)
- **CI/CD:** GitHub Actions
- **Monitoring:** Seq, Application Insights

### 📁 Project Structure

```
EliteAISystems/
├── src/
│   ├── Web/
│   │   └── EliteAI.Web.MVC/              # Public-facing website
│   ├── ApiGateway/
│   │   └── EliteAI.Gateway/              # YARP API Gateway
│   ├── Services/
│   │   ├── Identity/                     # Authentication & Authorization
│   │   ├── Course/                       # Course Management
│   │   ├── Payment/                      # Payment Processing
│   │   └── SaaS/                         # SaaS Platform Features
│   └── BuildingBlocks/                   # Shared libraries
├── deploy/
│   ├── docker-compose/                   # Local development
│   ├── kubernetes/                       # Production deployment
│   └── terraform/                        # Infrastructure as Code
├── tests/
│   ├── UnitTests/
│   └── IntegrationTests/
└── docs/                                 # Documentation

```

### 🚦 Getting Started

#### Prerequisites

- .NET 10.0 SDK
- Docker Desktop
- Visual Studio 2022 or VS Code
- SQL Server 2022 (or Docker container)

#### Local Development Setup

1. **Clone the repository:**
```bash
git clone https://github.com/yourusername/eliteaisystems.git
cd eliteaisystems
```

2. **Start infrastructure with Docker Compose:**
```bash
cd deploy/docker-compose
docker-compose up -d
```

This will start:
- SQL Server (port 1433)
- Redis (port 6379)
- RabbitMQ (port 5672, Management UI: 15672)
- Seq (port 5341)

3. **Run database migrations:**
```bash
cd src/Services/Identity/EliteAI.Identity.API
dotnet ef database update

cd ../../../Course/EliteAI.Course.API
dotnet ef database update
```

4. **Start services:**

Option A - Visual Studio:
- Open `EliteAISystems.sln`
- Set multiple startup projects
- Press F5

Option B - Command Line:
```bash
# Terminal 1 - Gateway
cd src/ApiGateway/EliteAI.Gateway
dotnet run

# Terminal 2 - Identity Service
cd src/Services/Identity/EliteAI.Identity.API
dotnet run

# Terminal 3 - Course Service
cd src/Services/Course/EliteAI.Course.API
dotnet run

# Terminal 4 - Web MVC
cd src/Web/EliteAI.Web.MVC
dotnet run
```

5. **Access the application:**
- Website: https://localhost:5005
- API Gateway: https://localhost:5000
- Identity API: https://localhost:5001
- Course API: https://localhost:5002
- RabbitMQ Management: http://localhost:15672 (admin/admin123)
- Seq Logs: http://localhost:5341

### 🐳 Docker Deployment

#### Build Docker Images:
```bash
# Build all images
docker-compose -f deploy/docker-compose/docker-compose.yml build

# Or build individually
docker build -t eliteai/web-mvc:latest -f src/Web/EliteAI.Web.MVC/Dockerfile .
docker build -t eliteai/identity-service:latest -f src/Services/Identity/EliteAI.Identity.API/Dockerfile .
```

#### Run with Docker Compose:
```bash
docker-compose -f deploy/docker-compose/docker-compose.yml up -d
```

### ☸️ Kubernetes Deployment

#### Prerequisites:
- Azure AKS cluster (or any Kubernetes cluster)
- kubectl configured
- Docker registry (Azure Container Registry)

#### Deploy to Kubernetes:

1. **Create namespace:**
```bash
kubectl create namespace eliteai-systems
```

2. **Apply configurations:**
```bash
kubectl apply -f deploy/kubernetes/deployments.yaml
```

3. **Check deployment status:**
```bash
kubectl get pods -n eliteai-systems
kubectl get services -n eliteai-systems
```

4. **View logs:**
```bash
kubectl logs -f deployment/web-mvc -n eliteai-systems
```

### 🔧 Configuration

#### appsettings.json

Key configuration sections:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=EliteAI;...",
    "Redis": "localhost:6379"
  },
  "JwtSettings": {
    "SecretKey": "your-secret-key",
    "Issuer": "EliteAIIdentityService",
    "Audience": "EliteAIClient",
    "ExpirationMinutes": 60
  },
  "ApiGateway": {
    "BaseUrl": "http://localhost:5000"
  },
  "SEO": {
    "SiteName": "Elite AI Systems",
    "BaseUrl": "https://eliteaisystems.com"
  }
}
```

### 🧪 Testing

#### Run Unit Tests:
```bash
dotnet test tests/UnitTests/
```

#### Run Integration Tests:
```bash
dotnet test tests/IntegrationTests/
```

#### Load Testing:
```bash
# Using k6
k6 run tests/LoadTests/api-load-test.js
```

### 📊 Monitoring & Logging

**Serilog Configuration:**
Logs are written to:
- Console (Development)
- Files (`logs/` directory)
- Seq (Centralized logging)

**Health Checks:**
- Identity Service: http://localhost:5001/health
- Course Service: http://localhost:5002/health
- Gateway: http://localhost:5000/health

### 🚀 CI/CD Pipeline

GitHub Actions workflow automatically:
1. Runs tests
2. Builds Docker images
3. Pushes to container registry
4. Deploys to staging
5. Runs smoke tests
6. Deploys to production (manual approval)

### 🔒 Security

- JWT authentication with refresh tokens
- HTTPS everywhere
- SQL injection protection (parameterized queries)
- XSS protection (Razor encoding)
- CSRF tokens
- Rate limiting
- Input validation
- CORS configuration

### 📈 Performance

**Optimizations implemented:**
- Response caching
- Distributed caching (Redis)
- Database query optimization
- Image optimization
- Minification & bundling
- CDN for static assets
- Horizontal scaling ready
- Connection pooling

### 🌐 SEO Features

- Meta tags optimization
- Open Graph tags
- Twitter Cards
- Structured data (Schema.org)
- Sitemap.xml
- Robots.txt
- Canonical URLs
- SEO-friendly URLs (slugs)

### 📱 Responsive Design

Fully responsive across:
- Desktop (1920px+)
- Laptop (1024px - 1920px)
- Tablet (768px - 1024px)
- Mobile (320px - 768px)

### 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Write/update tests
5. Submit a pull request

### 📄 License

This project is licensed under the MIT License.

### 👥 Team

**Elite AI Systems Development Team**
- Architecture & Backend
- Frontend Development
- DevOps & Infrastructure
- QA & Testing

### 📞 Support

- Documentation: https://docs.eliteaisystems.com
- Issues: https://github.com/yourusername/eliteaisystems/issues
- Email: support@eliteaisystems.com

### 🎯 Roadmap

**Phase 1 - Q1 2026** ✅
- [x] Core platform architecture
- [x] Identity & authentication
- [x] Course management system
- [x] Payment integration

**Phase 2 - Q2 2026**
- [ ] Advanced analytics
- [ ] AI-powered recommendations
- [ ] Mobile apps (iOS/Android)
- [ ] Advanced search

**Phase 3 - Q3 2026**
- [ ] Live streaming classes
- [ ] Interactive coding environments
- [ ] Peer code review system
- [ ] Certification program

**Phase 4 - Q4 2026**
- [ ] Enterprise features
- [ ] White-label solution
- [ ] Advanced reporting
- [ ] Multi-language support

---

Built with ❤️ by the Elite AI Systems Team
