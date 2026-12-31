# _FFSTD_ - Full list of registered syntaxis elements
**реализация от 31.12.2026**
### Based words (12)

* if
* else
* next
* break
* return
* mtd (сокр. method)
* singleton
* struct
* private
* try
* exc (try block)
* end (try block)

### Structures (2)

* for ... in ...
* else if 

### Types (16)

* int8
* int16
* int32
* int64
* string
* boolean
* uint8
* uint16
* uint32
* uint64
* float32
* float64
* none (Null не используется но тоже самое что и none)
* char
* byte
* ptr (pointer)

### Built‑in modules (3)

* System.Heap
* System.Heap.Static
* System.Console

### Symbols (many)

* **<**, **\>** - [Access Modifiers](access_modifiers.md) and logical operators
* **<!**, **!>** - [Access Modifiers](access_modifiers.md)
* **!**, **||**, **&&**, **==**, **===**, **>= (=>)**, **<= (=<)**, **!=** - logical operators
* **%**, **//**, **/**, **\***, **\*\***, **+**, **-** - math operators
* **\>>** - После указывается возвращаемый тип у метода
* **&**, **\*** - Работа с указателями
* **///** - коментарий
* **::**, **#** - импорт модулей
* **|** - конец уровня
* **T[n]** - [Массив определенного размера, определенного типа](lists.md)
* **T[]** - [Массив не определенного размера, определенного типа](lists.md)
* **^** - borrowing (feature)
* **=** - присваивание значения переменной
* **$** - formatted string literals

### Auto generated (2)

* **this.<...>** - Автоматически появляется в видимости методах структур (не синглтонов).
* **arg.<...>** - Автоматически появляется в видимости метода для явного разделения имен.