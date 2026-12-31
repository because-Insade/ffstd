# _FFSDT_ - import modules and structures
**реализация от 31.12.2026**

## Импорт структур (и синглотонов) из соседних файлов

Например у вас есть такая сруктура файлов внутри вашего проекта

```
(root folder)/
├─ arkgh.toml
└─ src/
    ├─ program.ff
    └─ my_structure.ff
```

рассмотрим файлы `program.ff` и `my_structure.ff`

**my_structure.ff**
```
singleton some_struct
    int16> number = 8080; 
|

mtd some_struct.set(int16> number) >> none
    if (arg.number == 9090)
        return;
    | 
    some_struct.number = arg.number;
|

mtd some_struct.get(none) >> int16 
    return some_struct.number;
|

```

**program.ff**
``` ffstd
# @src/my_structure::some_struct

/// # @src/my_structure
/// Тогда обращатся надо будет my_structure::some_struct.get();

# System::Console

singleton program|

mtd program.main(none) >> none
    Console.log(some_struct.get()); /// returned 8080
    some_struct.set(7070);
    Console.log(some_struct.get()); /// returned 7070

    some_struct.number = 1010; /// Ошибка
    /// Обратится на прямую не получится, нет модификатора доступа
    /// Чтобы ее прочитать надо в родительской структуре изменить модификатор
    /// <!int16> number = 8080; 
    ///
    /// Ну а чтобы и читать и записывать
    /// <int16> number = 8080; 
|
```

## Импорт структур (и синглтонов) из библиотек (featured)

Что-бы установить какую либо библиотеку используйте 
**`ffstd arkgh add <name>:1.0.0`** (Можно без версии)

и используйте
**`# <name>::<singleton>`**