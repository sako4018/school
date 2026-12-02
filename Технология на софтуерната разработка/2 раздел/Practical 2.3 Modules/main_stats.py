import math_stats as ms

measurements = [12.5, 15.0, 14.2, 18.8, 20.1, 11.4, 15.0]

print("--- Статистически анализ на измервания ---")
print("Данни:", measurements)
print(f"Средно аритметично (Mean): {ms.mean(measurements):.2f}")
print(f"Медиана (Median): {ms.median(measurements):.2f}")
print(f"Дисперсия (Variance): {ms.variance(measurements):.2f}")
