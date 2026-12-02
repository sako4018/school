import sys
import time
import random

# Подзадача A: пътища, в които Python търси модули
print("--- Системни пътища за търсене на модули (sys.path) ---")
number = 1
for path in sys.path:
    print(str(number) + ". " + path)
    number += 1


# Подзадача Б: текущо системно време
def display_current_time():
    current = time.ctime()  # например: Mon Jan  6 10:52:10 2025
    print("Текущо системно време: " + current)


# Подзадача В: 5 случайни числа от 1 до 26
def generate_random_numbers(count=5):
    numbers = []
    for i in range(count):
        numbers.append(random.randint(1, 26))
    print("Генерирани случайни числа (1-26): " + str(numbers))


print()
print("--- Тест на функциите ---")
display_current_time()
generate_random_numbers()
