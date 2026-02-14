# Contributing to Order-Inventory System

Thank you for your interest in contributing to this educational microservices project!

## ?? Project Goals

This is primarily an educational project designed to demonstrate:
- Microservices architecture patterns
- Clean Architecture principles
- .NET 8 best practices
- Docker containerization

## ?? How to Contribute

### Reporting Issues

If you find a bug or have a suggestion:

1. Check if the issue already exists in the [Issues](https://github.com/yourusername/OrderInventorySystem/issues) section
2. If not, create a new issue with:
   - Clear title and description
   - Steps to reproduce (for bugs)
   - Expected vs actual behavior
   - Environment details (OS, Docker version, etc.)

### Suggesting Enhancements

Enhancement suggestions are welcome! Please:
- Explain the use case
- Describe the expected behavior
- Consider if it aligns with the educational goals of the project

### Pull Requests

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Make your changes
4. Ensure the code builds without errors
5. Test your changes with Docker Compose
6. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
7. Push to the branch (`git push origin feature/AmazingFeature`)
8. Open a Pull Request

## ?? Development Guidelines

### Code Style

- Follow standard C# naming conventions
- Use meaningful variable and method names
- Keep methods small and focused (Single Responsibility Principle)
- Add XML comments for public APIs

### Architecture

- Maintain Clean Architecture layers (Domain ? Application ? Infrastructure)
- Don't introduce dependencies that violate the architecture
- Keep microservices independent (no direct database access between services)

### Testing

When adding features, consider:
- Unit tests for business logic
- Integration tests for API endpoints
- Manual testing with Swagger

### Documentation

- Update README.md if you add new features
- Update API_EXAMPLES.http with new endpoints
- Add comments for complex logic

## ?? Areas for Contribution

### Beginner-Friendly
- [ ] Add more seed data products
- [ ] Improve error messages
- [ ] Add more API documentation examples
- [ ] Fix typos in documentation

### Intermediate
- [ ] Add data validation with FluentValidation
- [ ] Implement unit tests
- [ ] Add health check endpoints
- [ ] Improve logging

### Advanced
- [ ] Add RabbitMQ for async communication
- [ ] Implement CQRS pattern
- [ ] Add distributed tracing
- [ ] Implement API Gateway

## ? Before Submitting

- [ ] Code builds successfully (`dotnet build`)
- [ ] Docker Compose runs without errors (`docker-compose up`)
- [ ] Changes are documented in PR description
- [ ] No breaking changes to existing APIs (unless discussed)

## ?? Questions?

Feel free to open an issue for questions or reach out via email.

## ?? License

By contributing, you agree that your contributions will be licensed under the MIT License.

---

Thank you for helping improve this project! ??
