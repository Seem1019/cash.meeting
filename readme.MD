# 🎮 Cash.Meeting Challenge

---

## 📋 Índice / Table of Contents

- [🇪🇸 Versión en Español](#-versión-en-español)
- [🇬🇧 English Version](#-english-version)

---

<a name="versión-en-español"></a>
## 🇪🇸 **Versión en Español**

¡Prepárate para demostrar tus habilidades como desarrollador .NET! Este reto está diseñado como una misión con niveles, puntos y logros. Cada paso completado te hará subir de nivel. ¿Aceptas el desafío?

---

### 🏆 **Niveles y Retos**

#### **Nivel 1: Corrección de errores** ✅
- **Objetivo:** El endpoint `search` falla en tiempo de ejecución. Encuentra el bug y corrígelo.
- **Solución:** Se registró `SearchTransactionsHandler` en el contenedor de dependencias con `AddScoped`.
- **Recompensa:** +50 XP  
- **Logro:** 🏅 *Bug Hunter*

---

#### **Nivel 2: Idempotencia y filtros** ✅
- **Objetivo:**  
  1. Haz que el endpoint `search` sea idempotente (el estado del sistema no debe cambiar).  
  2. Cambia el verbo HTTP adecuado.  
  3. Añade filtrado por lista de `TransactionType` (ejemplo: `["CASHIN", "SHIPOUT"]`).  
  4. No añadas lógica en `SearchTransactionsHandler.cs`.  
- **Solución:** Se cambió a `GET`, se creó `SearchTransactionsQuery` DTO para binding, se implementó filtrado por múltiples tipos.
- **Recompensa:** +100 XP  
- **Logro:** 🏅 *Clean Coder*

---

#### **Nivel 3: Tests unitarios** ✅
- **Objetivo:**  
  1. Añade tests unitarios para la clase `PagedResult`.  
  2. Responde: ¿Qué deberíamos testear en esta clase?  
  3. ¿Qué patrón o enfoque usarías para testear este tipo de clases?  
- **Solución:** 
  - ✅ 12 tests unitarios implementados con xUnit y FluentAssertions
  - ✅ Patrón AAA (Arrange-Act-Assert)
  - ✅ Theory/InlineData para casos múltiples
  - ✅ Tests con `TransactionDto` (tipo real de producción)
- **Recompensa:** +150 XP  
- **Logro:** 🏅 *Test Master*

**¿Qué testeamos?**
- ✅ Cálculo de `TotalPages` (división exacta, redondeo, casos borde)
- ✅ Inicialización de propiedades
- ✅ Manejo de valores por defecto
- ✅ Consistencia en múltiples llamadas
- ✅ Integración con `TransactionDto`

**Patrón utilizado:**
- **AAA Pattern** (Arrange-Act-Assert): Estructura clara de cada test
- **Theory con InlineData**: Para probar múltiples escenarios sin duplicar código
- **Naming Convention**: `[Method]_[Scenario]_[ExpectedBehavior]`
- **FluentAssertions**: Para assertions legibles y mejores mensajes de error

---

### 📊 **Puntuación Total:** 300 XP 🎉

---

## 📖 Documentación del Endpoint Search

### Cómo Ejecutar
```bash
dotnet run
```

La aplicación estará disponible en:
- **HTTPS**: `https://localhost:7221`
- **HTTP**: `http://localhost:5064`

---

### Conceptos Clave

#### 🔄 Idempotencia

El endpoint usa el verbo **GET**, lo que garantiza que múltiples llamadas con los mismos parámetros **siempre devuelven el mismo resultado** sin modificar el estado del sistema.

**Ejemplo:**
```bash
# Llamada 1
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1"

# Llamada 2 (idéntica)
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1"

# Resultado: Ambas devuelven exactamente la misma respuesta
```

✅ **Beneficio**: Seguro para reintentos automáticos, cacheable, y predecible.

---

#### 📄 Paginación

Controla cuántos resultados obtener y en qué página estás.

**Parámetros:**
- `PageSize`: Cantidad de elementos por página (ej: 10, 20, 50)
- `PageNumber`: Número de página (empieza en 1)

**Ejemplos:**
```bash
# Primera página con 10 elementos
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1"

# Segunda página con 20 elementos
curl "https://localhost:7221/search?PageSize=20&PageNumber=2&DeviceCode=ABC&DeviceId=1"

# Tercera página con 50 elementos
curl "https://localhost:7221/search?PageSize=50&PageNumber=3&DeviceCode=ABC&DeviceId=1"
```

**Respuesta:**
```json
{
  "items": [...],
  "totalCount": 150,
  "pageSize": 20,
  "pageNumber": 2,
  "totalPages": 8
}
```

---

#### 🔍 Filtrado por TransactionType

Permite buscar solo ciertos tipos de transacciones.

**Tipos disponibles:**

| Nombre    | Valor |
|-----------|-------|
| CASHOUT   | 1     |
| CASHIN    | 2     |
| SHIPOUT   | 3     |
| SHIPIN    | 4     |
| MOVEIN    | 6     |
| MOVEOUT   | 7     |

**Ejemplos:**
```bash
# Sin filtros (todas las transacciones)
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1"

# Solo transacciones CASHIN
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1&TransactionTypes=2"

# CASHIN y SHIPOUT
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1&TransactionTypes=2&TransactionTypes=3"

# Usando nombres de enum
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1&TransactionTypes=CASHIN&TransactionTypes=SHIPOUT"
```

---

### 🧪 Ejecutar Tests
```bash
# Ejecutar todos los tests
dotnet test

# Con detalle
dotnet test --logger "console;verbosity=detailed"
```

**Resultado esperado:**
```
Passed!  - Failed:     0, Passed:    26, Skipped:     0, Total:    26
```

---

### 📝 Notas

- Los parámetros son **case-sensitive**: usa `PageSize`, no `pagesize`
- El filtro `TransactionTypes` es **opcional**
- Sin filtros, se devuelven todos los tipos de transacciones
- El endpoint es **idempotente**: puede ser llamado múltiples veces de forma segura

---

[⬆️ Volver al índice](#-índice--table-of-contents)

---
---

<a name="english-version"></a>
## 🇬🇧 **English Version**

Get ready to showcase your .NET developer skills! This challenge is designed as a mission with levels, points, and achievements. Each completed step will level you up. Do you accept the challenge?

---

### 🏆 **Levels and Challenges**

#### **Level 1: Bug Fix** ✅
- **Goal:** The `search` endpoint throws a runtime error. Find the bug and fix it.
- **Solution:** Registered `SearchTransactionsHandler` in the dependency container with `AddScoped`.
- **Reward:** +50 XP  
- **Achievement:** 🏅 *Bug Hunter*

---

#### **Level 2: Idempotency and Filters** ✅
- **Goal:**  
  1. Make the `search` endpoint idempotent (system state should not change).  
  2. Change the HTTP verb accordingly.  
  3. Add filtering by a list of `TransactionType` (e.g., `["CASHIN", "SHIPOUT"]`).  
  4. Do not add logic to `SearchTransactionsHandler.cs`.  
- **Solution:** Changed to `GET`, created `SearchTransactionsQuery` DTO for binding, implemented filtering by multiple types.
- **Reward:** +100 XP  
- **Achievement:** 🏅 *Clean Coder*

---

#### **Level 3: Unit Tests** ✅
- **Goal:**  
  1. Add unit tests for the `PagedResult` class.  
  2. Answer: What should we test in this class?  
  3. Which pattern or approach would you use for testing this type of class?  
- **Solution:**
  - ✅ 12 unit tests implemented with xUnit and FluentAssertions
  - ✅ AAA Pattern (Arrange-Act-Assert)
  - ✅ Theory/InlineData for multiple scenarios
  - ✅ Tests using `TransactionDto` (real production type)
- **Reward:** +150 XP  
- **Achievement:** 🏅 *Test Master*

**What we test:**
- ✅ `TotalPages` calculation (exact division, rounding, edge cases)
- ✅ Property initialization
- ✅ Default value handling
- ✅ Consistency across multiple calls
- ✅ Integration with `TransactionDto`

**Pattern used:**
- **AAA Pattern** (Arrange-Act-Assert): Clear structure for each test
- **Theory with InlineData**: Test multiple scenarios without code duplication
- **Naming Convention**: `[Method]_[Scenario]_[ExpectedBehavior]`
- **FluentAssertions**: Readable assertions and better error messages

---

### 📊 **Total Score:** 300 XP 🎉

---

## 📖 Search Endpoint Documentation

### How to Run
```bash
dotnet run
```

The application will be available at:
- **HTTPS**: `https://localhost:7221`
- **HTTP**: `http://localhost:5064`

---

### Key Concepts

#### 🔄 Idempotency

The endpoint uses the **GET** verb, which ensures that multiple calls with the same parameters **always return the same result** without modifying the system state.

**Example:**
```bash
# Call 1
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1"

# Call 2 (identical)
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1"

# Result: Both return exactly the same response
```

✅ **Benefit**: Safe for automatic retries, cacheable, and predictable.

---

#### 📄 Pagination

Controls how many results to retrieve and which page you're on.

**Parameters:**
- `PageSize`: Number of elements per page (e.g., 10, 20, 50)
- `PageNumber`: Page number (starts at 1)

**Examples:**
```bash
# First page with 10 elements
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1"

# Second page with 20 elements
curl "https://localhost:7221/search?PageSize=20&PageNumber=2&DeviceCode=ABC&DeviceId=1"

# Third page with 50 elements
curl "https://localhost:7221/search?PageSize=50&PageNumber=3&DeviceCode=ABC&DeviceId=1"
```

**Response:**
```json
{
  "items": [...],
  "totalCount": 150,
  "pageSize": 20,
  "pageNumber": 2,
  "totalPages": 8
}
```

---

#### 🔍 Filtering by TransactionType

Allows searching for specific transaction types only.

**Available types:**

| Name      | Value |
|-----------|-------|
| CASHOUT   | 1     |
| CASHIN    | 2     |
| SHIPOUT   | 3     |
| SHIPIN    | 4     |
| MOVEIN    | 6     |
| MOVEOUT   | 7     |

**Examples:**
```bash
# No filters (all transactions)
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1"

# Only CASHIN transactions
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1&TransactionTypes=2"

# CASHIN and SHIPOUT
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1&TransactionTypes=2&TransactionTypes=3"

# Using enum names
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1&TransactionTypes=CASHIN&TransactionTypes=SHIPOUT"
```

---

### 🧪 Running Tests
```bash
# Run all tests
dotnet test

# With details
dotnet test --logger "console;verbosity=detailed"
```

**Expected result:**
```
Passed!  - Failed:     0, Passed:    26, Skipped:     0, Total:    26
```

---

### 📝 Notes

- Parameters are **case-sensitive**: use `PageSize`, not `pagesize`
- The `TransactionTypes` filter is **optional**
- Without filters, all transaction types are returned
- The endpoint is **idempotent**: can be called multiple times safely

---

### ⏱ **Recommended Time**
- 1 hour (like a speedrun!). Completing all challenges is not mandatory; the goal is to show your way of thinking and working.

---

### ✅ **Tips**
- Make atomic commits with clear messages (like game checkpoints).
- Feel free to use *vibe coding*.
- Have fun and show your best!

---

[⬆️ Back to index](#-índice--table-of-contents)