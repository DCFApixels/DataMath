![DataMath](https://user-images.githubusercontent.com/99481254/229620718-0b1a6ab5-3b03-430c-a51c-49167ed56a24.png)

# DataMath

Векторная математика на C# для игр. Векторные типы и перестановки компонент напоминают HLSL, а функции собраны в статическом классе `DM`. Библиотеку можно использовать в Unity и в обычном .NET без сторонних пакетов.

```csharp
using System;
using DCFApixels.DataMath;
using static DCFApixels.DataMath.DM;

float3 position = new float3(4, 0, 2);
float3 target = new float3(7, 0, 6);
float3 direction = NormalizeSafe(target - position);
float2 onMap = direction.xz;                   // (0.6, 0.8)
float3 next = MoveTowards(position, target, 2f);
bool inside = All(next >= 0f) && All(next < 10f);
```

## Подключение

- **Unity 6000.0 и новее.** В Package Manager выберите установку из Git URL и укажите `https://github.com/DCFApixels/DataMath.git#dev` для ветки разработки. Для локальной разработки можно положить один клон в `Assets/DataMath`. Не подключайте обе копии одновременно.
- **Своя сборка Unity.** Добавьте ссылку на `DCFApixels.DataMath` в её `.asmdef`. Разрешение на unsafe-код уже задано для самой библиотеки.
- **Обычный .NET.** Подключите [DataMath.csproj](DataMath.csproj) через ProjectReference. Целевые платформы — .NET Standard 2.1 и .NET 8. Исходники используют C# 9.
- **Воспроизводимые сборки.** Для проекта, которому нужен неизменный API, закрепите ревизию Git вместо плавающей ветки. В разработке API ещё меняется.

## Векторы и маски

Доступны `bool`, `int`, `uint`, `float` и `double` в размерностях 2–4. Сравнение векторов даёт покомпонентную маску. Используйте `All` и `Any` для свёртки, а `Select` для выбора компонент. Метод `Equals` сравнивает значения целиком и согласован с `GetHashCode`.

```csharp
var v = new float3(1f, -2f, 3f);
v.xy = v.yx;                                 // (-2, 1, 3)
float3 nonNegative = Select(float3.zero, v, v > 0f); // (0, 1, 3)

if (SwizzleUtility.TryParse("z_yx", out var order))
{
    float4 result = new float4(v, order);      // (3, 0, 1, -2)
}
```

Для фиксированного порядка используйте свойства вроде `v.xzy`. Для динамического порядка `TryParse` принимает от одного до четырёх символов `xyzw`, `rgba` и `_` без учёта регистра. Подчёркивание и отсутствующая ось дают ноль.

Числовые векторы, булевы векторы, цвета и `quat` читают компоненты из `ReadOnlySpan<T>`. `TryCopyTo` не изменяет короткий буфер. Прямой `foreach` по вектору использует перечислитель-структуру.

```csharp
Span<float> buffer = stackalloc float[4];
var rotation = FromEulerDegrees(0f, 90f, 0f);
rotation.CopyTo(buffer);                     // x, y, z, w
var copy = new quat(buffer);
```

## Диапазоны и отрезки

| Тип | Что хранят поля | Применение |
| --- | --- | --- |
| `line1` … `line4`, `intline1` … `intline4` | Две точки `a` и `b` | Диапазоны, интерполяция между точками |
| `ray1` … `ray4`, `intray1` … `intray4` | Начало `src` и смещение `dir` | Позиция и смещение до второй точки |

`dir` может иметь произвольную длину. `GetPoint(segment, t)` использует параметр отрезка, поэтому `t = 1` даёт вторую точку. `Contains` проверяет конечный отрезок. Допуск задаётся в единицах координат.

```csharp
var decreasing = new line1(8f, 2f);
float sample = Lerp(decreasing, 0.25f);       // 6.5
float bounded = Clamp(10f, decreasing);       // 8
bool ok = TryIntersection(decreasing, new line1(6f, 10f), out var common);
// ok == true, common = [6, 8]
```

`Lerp` и `UnLerp` учитывают направление. `Clamp`, `Repeat` и `PingPong` для интервалов работают по упорядоченным границам. Для совпадающих концов `UnLerp` возвращает ноль. `TryIntersection` для `line1` и `intline1` считает касание пересечением, а для непересекающихся интервалов возвращает `false` и `default`.

## Повороты и сетки

- `FromEuler`, `ToEuler`, `FromAxisAngle`, `ToAxisAngle` и `AngleRad` используют радианы. `FromEulerDegrees`, `ToEulerDegrees`, `Angle(quat, quat)` и `RotateTowards` используют градусы. Порядок Эйлера по умолчанию — ZXY.
- Для вырожденных входов есть `NormalizeSafe`, `InverseSafe` и `LookRotationSafe`. Для кватернионов стандартное резервное значение — `quat.Identity`.
- В `DMGrid` первая ось в `AxisOrder` меняется быстрее остальных. В 4D доступны все 24 перестановки. Размеры должны быть положительными, линейный индекс должен помещаться в `int`. Проверьте `Contains` или `IsIndexValid` перед преобразованием внешних данных.
- `AAEuler` поворачивает ячейки на кратные 90° в порядке Z, Y, X. Для обратного преобразования используйте `InverseRotatePoint` с исходными размерами. Оператор `!` только меняет знаки отдельных углов.

```csharp
int3 size = new int3(2, 3, 5);
int3 cell = new int3(1, 0, 4);
var turn = new AAEuler(new float3(0, 0, 90));
int3 rotated = turn.RotatePoint(cell, size);
int index = DMGrid.ToIndex(rotated, turn.RotateSize(size));
int3 original = turn.InverseRotatePoint(rotated, size);
```

## Генераторы

`XorRandom` даёт псевдослучайные значения. Для равномерного покрытия пространства точками есть `QuasiRandom` и `SobolRandom`. Это изменяемые структуры. Передавайте генератор по `ref`, чтобы сохранять его состояние между вызовами без упаковки.

```csharp
static int Roll<T>(ref T rng) where T : struct, IRandom
{
    return rng.NextInt(1, 7);
}

var rng = new XorRandom(42u);
int die = Roll(ref rng);
```

Для двух конечных границ используется полуинтервал от меньшей включительно до большей исключительно. При совпадении границ результат равен границе, состояние продвигается. Нулевой `XorRandom` начинает работу с фиксированного ненулевого состояния.

`GetRandomWeighted` принимает нормализованную выборку. Неположительные и неконечные веса пропускаются, значение 1 выбирает последний положительный вес. При отсутствии подходящих весов используется равномерный выбор из непустой коллекции.

## Цвета и инспектор

`color` хранит RGBA в четырёх `float`, `color32` — в четырёх байтах, `colorhsv` — тон, насыщенность, яркость и альфу. Тон циклический с периодом 1. `new color32(0xFF8000FFu)` и `ToRgba32()` используют порядок `0xRRGGBBAA`.

В Unity доступны преобразования к векторам, цветам и кватернионам движка. Для настройки инспектора подключите `DCFApixels.DataMath.DisplayAttributes`.

```csharp
[VectorField("xz")] public float3 position;
[ClampedRange(0, 100)] public line1 health;
[MinMaxRange] public intline1 damage;
[FromToRange] public ray1 movement;
[EulerField] public quat rotation;
```

## Переход со старой версии

- **Двоичные данные.** Размер `color32` уменьшился с 16 до 4 байт. Если старый буфер записан копированием памяти, прочитайте первые четыре байта каждой старой записи с шагом 16. Для обычных сериализованных полей Unity имена каналов сохранены.
- **Цвета.** Конструктор `color32(r, g, b)` даёт альфу 255. Преобразование к байтам ограничивает каналы и округляет их. В `colorhsv` оси XYZW соответствуют HSVA.
- **Повторяемость.** Изменились хеши векторов и ограниченные выборки `long` и `ulong` у квазислучайных генераторов. Не используйте хеш как постоянный идентификатор. Для воспроизведения старых записей сохраняйте ревизию библиотеки вместе с начальным состоянием.
- **Целые числа.** Квадрат длины целочисленного диапазона по-прежнему имеет тип `int`. Для больших координат приводите компоненты к `double` до вычисления разностей и квадратов. `DMGrid.LinearSize` проверяет переполнение. Сохранено написание `LineralSize` для старого кода.
- **Индексаторы.** Допустимы индексы от нуля до `Count - 1`. Включённый вручную символ `DCFADATAMATH_DISABLE_SANITIZE_CHECKS` может отключить проверку небезопасных индексаторов в Release. Оставляйте её включённой для внешних данных.

## Проверки

В [Tests~](Tests~/) находятся независимые наборы проверок. Папка исключена из обычного импорта Unity. Каждый файл `*Tests.cs` содержит статический метод `Run()`, возвращающий число пройденных проверок. При ошибке он бросает исключение с описанием случая.

В подключённом Unity Editor с Pipeline можно выполнить отдельный набор после компиляции проекта. Подставьте путь к проекту и уточните путь к файлу, если библиотека находится вне `Assets/DataMath`.

```powershell
unity command run_script --file "Assets/DataMath/Tests~/GridTests.cs" --entry GridTests.Run --project-path "<путь к проекту>" --format json
```

Для самостоятельного использования библиотеки вне игрового проекта предусмотрен [консольный тестовый проект .NET 8](Tests~/DataMath.Tests.csproj). Он запускает те же наборы без Unity-зависимых проверок.
