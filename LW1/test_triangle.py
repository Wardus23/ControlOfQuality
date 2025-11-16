import subprocess
import os

def run_triangle_test(a, b, c):
    try:
        result = subprocess.run(
            ['python', 'triangle.py', str(a), str(b), str(c)],
            capture_output=True,
            text=True,
            timeout=5
        )
        return result.stdout.strip()
    except subprocess.TimeoutExpired:
        return "неизвестная ошибка"
    except Exception:
        return "неизвестная ошибка"

def run_tests(test_file_path):
    if not os.path.exists(test_file_path):
        print(f"Ошибка: Файл {test_file_path} не найден")
        return
    
    passed_tests = 0
    failed_tests = 0
    
    print("Запуск тестов...")
    print("=" * 80)
    
    with open(test_file_path, 'r', encoding='utf-8') as file:
        for line_num, line in enumerate(file, 1):
            line = line.strip()
            if not line or line.startswith('#'):
                continue
            parts = line.split('|')
            if len(parts) != 2:
                print(f"Ошибка формата в строке {line_num}: {line}")
                continue
            
            input_data = parts[0].strip()
            expected = parts[1].strip().lower()
            inputs = input_data.split()
            if len(inputs) != 3:
                print(f"Ошибка: неверное количество аргументов в строке {line_num}")
                continue
            
            a, b, c = inputs
            actual = run_triangle_test(a, b, c)
            if actual.lower() == expected:
                print(f"✓ Тест {line_num}: PASSED | Вход: {a} {b} {c} | Ожидалось: {expected} | Получено: {actual}")
                passed_tests += 1
            else:
                print(f"✗ Тест {line_num}: FAILED | Вход: {a} {b} {c} | Ожидалось: {expected} | Получено: {actual}")
                failed_tests += 1
    
    print("=" * 80)
    print(f"Итог: {passed_tests} тестов пройдено, {failed_tests} тестов не пройдено")
    
    if failed_tests == 0:
        print("🎉 Все тесты пройдены успешно!")
    else:
        print("❌ Есть непройденные тесты")

def main():
    test_file = "test_cases.txt"
    run_tests(test_file)

if __name__ == "__main__":
    main()