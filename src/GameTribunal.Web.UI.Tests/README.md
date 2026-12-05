# GameTribunal UI Tests

Pruebas automatizadas de interfaz de usuario con Playwright para .NET.

## Objetivo

Validar que la interfaz del juego funciona correctamente en múltiples dispositivos y cumple con estándares de accesibilidad.

## Ejecución Rápida

```bash
# Instalar navegadores Playwright (primera vez)
dotnet build
pwsh bin/Debug/net11.0/playwright.ps1 install chromium

# Ejecutar todas las pruebas
dotnet test

# Ejecutar categoría específica
dotnet test --filter "FullyQualifiedName~AccessibilityTests"
```

Las pruebas usan Chromium en modo headless contra Kestrel en loopback. No requieren Aspire ni el túnel de desarrollo.

## Documentación Completa

Para información detallada sobre la suite de testing (Unit Tests y UI Tests), consulta:

📚 **[docs/testing.md](../../docs/testing.md)**

Incluye:
- Estrategia de testing completa
- Cobertura de tests unitarios y de UI
- Comandos avanzados de ejecución
- Best practices y convenciones
- Métricas y roadmap
