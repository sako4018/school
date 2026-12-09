# Задача 5: клас Student с dunder методи
class Student:
    def __init__(self, name, student_id):
        self.name = name
        self.student_id = student_id
        self.grades = []

    def add_grade(self, grade):
        if grade >= 2 and grade <= 6:
            self.grades.append(grade)
        else:
            print(f"Невалидна оценка {grade} за {self.name}.")

    def get_average(self):
        if len(self.grades) == 0:
            return 0.0
        total = 0
        for grade in self.grades:
            total = total + grade
        return total / len(self.grades)

    def __str__(self):
        return f"Ученик: {self.name} (№{self.student_id}) | Среден успех: {self.get_average():.2f}"

    def __len__(self):
        return len(self.grades)


s1 = Student("Георги Петров", 101)
s1.add_grade(6)
s1.add_grade(5.5)
s1.add_grade(6)

s2 = Student("Мария Стоянова", 102)
s2.add_grade(6)
s2.add_grade(6)
s2.add_grade(6)
s2.add_grade(5)

s3 = Student("Димитър Колев", 103)
s3.add_grade(4.5)
s3.add_grade(5)
s3.add_grade(4)

students = [s1, s2, s3]

best = None
for student in students:
    print(f"{student} | Оценки: {len(student)}")
    if best is None or student.get_average() > best.get_average():
        best = student

print()
print(f"Първенец: {best.name} със среден успех {best.get_average():.2f}")
