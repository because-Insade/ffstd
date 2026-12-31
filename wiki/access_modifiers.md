# _FFSTD_ - Модификаторы доступа

**реализация от 30.12.2026**


> При создании переменной **вокруг ее типа нужно указать ее модификатор доступа** 

Ниже перечислены все варианты модификаторов доступа 
Также реализации описывают только статичиские структуры (singleton)
На данный момент для обычных структур реализация не определена

# Обычная переменная (`T>`)
доступна только в области видимости своего метода / структуры (зависит от того где ее создать)

> **Пример кода (создание в методе)**
``` ffstd
singleton program|

mtd program.main(none) >> none
    string> SimpleText = "Hello, World!";
    log(SimpleText); /// Всё отлично!
|

mtd program.update(none) >> none
    log(SimpleText) /// Ошибка
    /// Переменная SimpleText доступна только в `main`
|
```

> **Пример кода (создание в структуре)**

``` ffstd
singleton program
    string> SimpleText = "Hello, World!";
|

mtd program.main(none) >> none
    log(SimpleText); /// Всё отлично!
|

mtd program.update(none) >> none
    log(SimpleText) /// Всё отлично!
|
```

Но в других структурах она не доступна

# Глобальная переменная (`<T>`)

Переменная становится доступна на 1 уровень ниже

> **Пример кода (создание в методе)**
``` ffstd
singleton program|

mtd program.main(none) >> none
    <string> SimpleText = "Hello, World!";
    log(SimpleText); /// Всё отлично!
|

mtd program.update(none) >> none
    log(SimpleText) /// Всё отлично!
|
```

В данном случае переменная **`SimpleText`** переходит в **`struct program`** (автоматически внутри компилятора)

```
singleton program
    string> SimpleText = "Hello, World!";
|
```

И логично что стрелка пропала, ведь теперь **`string> SimpleText`** в стрктуре соответствует **`<string> SimpleText`** в методе этой же структуры

> **Пример кода (создание в структуре)**

```
singleton program
    <string> SimpleText = "Hello, World!";
|
```
 
В данном случае переменная будет доуступна в других методах других структурах:
```
singleton another_struct|

mtd another_struct.main(none) >> none
    log(program.SimpleText); // Всё отлично!
|

```


# Приватная (`<!T>`)

Изменять ее может только структура или метод в которой она реализованна

> **Пример кода (создание в методе)**

```
singleton program|

mtd program.main(none) >> none
    <!string> SimpleText = "Hello, World!";
    log(SimpleText); /// Всё отлично!
|

mtd program.update(none) >> none
    log(SimpleText); /// Всё отлично!
    SimpleText = "Bye, World!"; /// Ошибка!
|
```

> **Пример кода (создание в структуре)**

```
singleton program
    <!string> SimpleText = "Hello, World!";
|

mtd program.main(none) >> none
    log(SimpleText); /// Всё отлично!
    SimpleText = "Bye, World!"; /// Всё отлично!
|

mtd program.update(none) >> none
    log(SimpleText); /// Всё отлично!
    SimpleText = "Bye, World!"; /// Всё отлично!
|

singleton another_struct|

mtd another_struct.main(none) >> none
    log(program.SimpleText); /// Всё отлично!
    program.SimpleText = "Bye, World!"; /// Ошибка!
|
```

# Константа (`<!T!>`)

Создать такую переменную можно только в структуре, если попытатся создать ее в методе то выдаст ошибку.

> **Пример кода**

``` ffstd
singleton program
    <!string!> SimpleText = "Hello, World!";
|

mtd program.main(none) >> none
    log(SimpleText); /// Всё отлично!
    SimpleText = "Bye, World!"; /// Ошибка!
|

singleton another_struct|

mtd another_struct.main(none) >> none
    log(program.SimpleText); /// Всё отлично!
    program.SimpleText = "Bye, World!"; /// Ошибка!
|
```