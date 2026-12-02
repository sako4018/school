from math import pi


def surface_area(r):
    if r < 0:
        raise ValueError("Радиусът не може да бъде отрицателно число!")
    return 4 * pi * r ** 2


def volume(r):
    if r < 0:
        raise ValueError("Радиусът не може да бъде отрицателно число!")
    return (4 / 3) * pi * r ** 3


radius = 5.0
s = surface_area(radius)
v = volume(radius)
print(f"При радиус r = {radius}:")
print(f"Повърхнина на сферата: {s:.2f}")
print(f"Обем на сферата: {v:.2f}")
