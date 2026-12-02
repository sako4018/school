# Практическо упражнение 2.3 - Работа с модули в Python

Решения на петте задачи от упражнението.

| Файл | Какво прави |
|------|-------------|
| `task1_standard_modules.py` | `sys.path`, `time.ctime()`, 5 случайни числа с `random` |
| `task2_sphere.py` | повърхнина и обем на сфера (`from math import pi`) |
| `triangle_utils.py` + `main_triangle.py` | собствен модул за триъгълници и програма, която го ползва |
| `list_utils.py` + `main_lists.py` | сечение, обединение, разлика, обръщане и въвеждане на списък |
| `math_stats.py` + `main_stats.py` | средно аритметично, медиана, дисперсия (`import math_stats as ms`) |

## Как се пуска

Модулите се импортират от същата папка, затова се влиза в нея:

```
cd "2 раздел/Practical 2.3 Modules"
python3 task1_standard_modules.py
python3 main_triangle.py
python3 main_lists.py
python3 main_stats.py
```

## Пример (`main_stats.py`)

```
Средно аритметично (Mean): 15.29
Медиана (Median): 15.00
Дисперсия (Variance): 8.53
```
