import sys

def triangle_type(a, b, c):
    try:
        a = float(a)
        b = float(b)
        c = float(c)
        
        if a <= 0 or b <= 0 or c <= 0:
            return "не треугольник"
        if (a + b <= c) or (a + c <= b) or (b + c <= a):
            return "не треугольник"
        if a == b == c:
            return "равносторонний"
        elif a == b or a == c or b == c:
            return "равнобедренный"
        else:
            return "обычный"
            
    except (ValueError, TypeError):
        return "не треугольник"

def main():
    if len(sys.argv) != 4:
        print("неизвестная ошибка")
        sys.exit(1)
    
    try:
        a, b, c = sys.argv[1], sys.argv[2], sys.argv[3]
        result = triangle_type(a, b, c)
        print(result)
    except Exception:
        print("неизвестная ошибка")
        sys.exit(1)

if __name__ == "__main__":
    main()