# Задача 3: статичен метод в ClassOne
class ClassOne:
    def __init__(self, p1, p2):
        self.p1 = p1
        self.p2 = p2

    @staticmethod
    def square(p3):
        print(f"{p3} на квадрат е {p3 * p3}")


obj = ClassOne(10, 20)
print(f"p1 = {obj.p1}, p2 = {obj.p2}")

# през класа
ClassOne.square(5)

# през обекта
obj.square(8)
