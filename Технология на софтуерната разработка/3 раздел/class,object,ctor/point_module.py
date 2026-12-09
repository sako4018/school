# Задача 4: модул с класа Point
class Point:
    count = 0  # атрибут на класа - общ за всички точки

    def __init__(self, x=0, y=0):
        self.x = x
        self.y = y
        Point.count = Point.count + 1

    def __str__(self):
        return f"Point({self.x}, {self.y})"

    @classmethod
    def get_count(cls):
        return cls.count

    @staticmethod
    def distance(p1, p2):
        dx = p1.x - p2.x
        dy = p1.y - p2.y
        return (dx * dx + dy * dy) ** 0.5
