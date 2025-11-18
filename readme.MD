# 🎮 Cash.Meeting Challenge

---

## 🇪🇸 **Bienvenido al desafío Cash.Meeting**

¡Prepárate para demostrar tus habilidades como desarrollador .NET! Este reto está diseñado como una misión con niveles, puntos y logros. Cada paso completado te hará subir de nivel. ¿Aceptas el desafío?

---

### 🏆 **Niveles y Retos**

#### **Nivel 1: Corrección de errores**
- **Objetivo:** El endpoint `search` falla en tiempo de ejecución. Encuentra el bug y corrígelo.
- **Recompensa:** +50 XP  
- **Logro:** 🏅 *Bug Hunter*

---

#### **Nivel 2: Idempotencia y filtros**
- **Objetivo:**  
  1. Haz que el endpoint `search` sea idempotente (el estado del sistema no debe cambiar).  
  2. Cambia el verbo HTTP adecuado.  
  3. Añade filtrado por lista de `TransactionType` (ejemplo: `["CASHIN", "SHIPOUT"]`).  
  4. No añadas lógica en `SearchTransactionsHandler.cs`.  
  5. Explica cómo ejecutar tu solución en este README.  
- **Recompensa:** +100 XP  
- **Logro:** 🏅 *Clean Coder*

---

#### **Nivel 3: Tests unitarios**
- **Objetivo:**  
  1. Añade tests unitarios para la clase `PagedResult`.  
  2. Responde: ¿Qué deberíamos testear en esta clase?  
  3. ¿Qué patrón o enfoque usarías para testear este tipo de clases?  
- **Recompensa:** +150 XP  
- **Logro:** 🏅 *Test Master*

---

### ⏱ **Tiempo recomendado**
- 1 hora (¡como un speedrun!). No es obligatorio completar todos los retos, lo importante es mostrar tu forma de trabajar y pensar.

---

### ✅ **Consejos**
- Haz commits atómicos con mensajes claros (como checkpoints en un juego).
- Puedes usar *vibe coding* si lo deseas.
- ¡Diviértete y demuestra tu mejor versión!

---

## 🇬🇧 **Welcome to the Cash.Meeting Challenge**

Get ready to showcase your .NET developer skills! This challenge is designed as a mission with levels, points, and achievements. Each completed step will level you up. Do you accept the challenge?

---

### 🏆 **Levels and Challenges**

#### **Level 1: Bug Fix**
- **Goal:** The `search` endpoint throws a runtime error. Find the bug and fix it.
- **Reward:** +50 XP  
- **Achievement:** 🏅 *Bug Hunter*

---

#### **Level 2: Idempotency and Filters**
- **Goal:**  
  1. Make the `search` endpoint idempotent (system state should not change).  
  2. Change the HTTP verb accordingly.  
  3. Add filtering by a list of `TransactionType` (e.g., `["CASHIN", "SHIPOUT"]`).  
  4. Do not add logic to `SearchTransactionsHandler.cs`.  
  5. Explain how to run your solution in this README.  
- **Reward:** +100 XP  
- **Achievement:** 🏅 *Clean Coder*

---

#### **Level 3: Unit Tests**
- **Goal:**  
  1. Add unit tests for the `PagedResult` class.  
  2. Answer: What should we test in this class?  
  3. Which pattern or approach would you use for testing this type of class?  
- **Reward:** +150 XP  
- **Achievement:** 🏅 *Test Master*

---

### ⏱ **Recommended Time**
- 1 hour (like a speedrun!). Completing all challenges is not mandatory; the goal is to show your way of thinking and working.

---

### ✅ **Tips**
- Make atomic commits with clear messages (like game checkpoints).
- Feel free to use *vibe coding*.
- Have fun and show your best!

## Search Transactions Endpoint

### Descripción

Endpoint `GET /search` para buscar transacciones con soporte para **paginación**, **filtrado por tipo** y **operaciones idempotentes**.

---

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

##### Sin filtros (todas las transacciones)
```bash
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1"
```

##### Solo transacciones CASHIN
```bash
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1&TransactionTypes=2"
```

##### Solo CASHIN y SHIPOUT
```bash
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1&TransactionTypes=2&TransactionTypes=3"
```

##### Usando nombres de enum (en lugar de valores numéricos)
```bash
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1&TransactionTypes=CASHIN&TransactionTypes=SHIPOUT"
```

##### Múltiples tipos
```bash
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=ABC&DeviceId=1&TransactionTypes=1&TransactionTypes=2&TransactionTypes=3"
```

---

### Ejemplos Completos

#### Escenario 1: Buscar todas las transacciones de un dispositivo
```bash
curl "https://localhost:7221/search?PageSize=20&PageNumber=1&DeviceCode=POS001&DeviceId=100"
```

#### Escenario 2: Solo transacciones de entrada de efectivo (CASHIN) del dispositivo
```bash
curl "https://localhost:7221/search?PageSize=20&PageNumber=1&DeviceCode=POS001&DeviceId=100&TransactionTypes=CASHIN"
```

#### Escenario 3: Ver movimientos de inventario (SHIPIN y SHIPOUT)
```bash
curl "https://localhost:7221/search?PageSize=50&PageNumber=1&DeviceCode=WAREHOUSE01&DeviceId=200&TransactionTypes=SHIPIN&TransactionTypes=SHIPOUT"
```

#### Escenario 4: Navegación de páginas
```bash
# Página 1
curl "https://localhost:7221/search?PageSize=10&PageNumber=1&DeviceCode=POS001&DeviceId=100"

# Página 2
curl "https://localhost:7221/search?PageSize=10&PageNumber=2&DeviceCode=POS001&DeviceId=100"

# Página 3
curl "https://localhost:7221/search?PageSize=10&PageNumber=3&DeviceCode=POS001&DeviceId=100"
```

---

### Respuesta de Ejemplo

```json
{
  "items": [],
  "totalCount": 0,
  "pageSize": 10,
  "pageNumber": 1,
  "totalPages": 0
}
```

- **items**: Lista de transacciones encontradas
- **totalCount**: Total de transacciones que cumplen el criterio
- **pageSize**: Tamaño de página solicitado
- **pageNumber**: Página actual
- **totalPages**: Total de páginas disponibles

---

### Notas

- Los parámetros son **case-sensitive**: usa `PageSize`, no `pagesize`
- El filtro `TransactionTypes` es **opcional**
- Sin filtros, se devuelven todos los tipos de transacciones
- El endpoint es **idempotente**: puede ser llamado múltiples veces de forma segura