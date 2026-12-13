5.1
Spēlētāja progress ir jāraksta user://, lai programma varētu rediģēt un piekļūt faila saturam.
FileAccess pārbaude pasargā spēli, ievadot nulles vērtību, ja fails netiek atrasts.
5.2
Otrais arguments pievieno atkāpes, lai JSON fails būtu sadalīts pa rindām.
JSON fails ir ērts, jo to ir viegli atvērt teksta redaktorā, bet, vienlaikus ir viegli failu sabojāt - izdēšot kādu rakstzīmi.
5.4
Katrā palaišanas reizē labirintu ir iespējams iziet.
Random Walk izveido nejaušus labirintus.  Flood Fill no "aizpilda" visas sasniedzamās ejas un pārbauda, vai izeja ir sasniedzama, ja nav, labirintu ģenerē no jauna.

## 5.5. Algoritmu efektivitātes mērījumi

### 1. uzdevums: LinearPass O(n) pret QuadraticPass O(n²)
- n = 200: O(n) = 68 μs, O(n²) = 241 μs
- n = 2000: O(n) = 5 μs, O(n²) = 25856 μs

### 2. un 3. uzdevums: Katra kadra meklēšanas optimizācija (_Process)
| Slodze (ObjectCount) | List ligzdotais cikls O(n²) (μs / FPS) | Dictionary meklēšana O(n) (μs / FPS) |
| :--- | :--- | :--- |
| Parasta (800 objekti) | 3680 μs (60 FPS) | 38 μs (60 FPS) |
| Dubulta (1600 objekti) | 13568 μs (60 FPS) | 80 μs (60 FPS) |

**Secinājums:** Dubultojot objektu skaitu, O(n²) laiks pieauga ~2,2 reizes , bet Dictionary laiks pieauga ~2,1 reizes.
