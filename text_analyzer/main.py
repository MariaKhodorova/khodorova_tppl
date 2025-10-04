from collections import Counter

def analyze_file(filename, options):
    try:
        with open(filename, 'r', encoding='utf-8') as file:
            lines = file.readlines()
        
        stats = {}
        if 'строк' in options: stats['строк'] = len(lines)
        if 'символов' in options: stats['символов'] = sum(len(line) for line in lines)
        if 'пустых_строк' in options: stats['пустых_строк'] = sum(1 for line in lines if not line.strip())
        if 'частота_символов' in options: stats['частота_символов'] = dict(Counter("".join(lines)))
        
        return stats
    except FileNotFoundError:
        return {"error": "Файл не найден"}
    except Exception as e:
        return {"error": f"Ошибка: {e}"}

filename = input("Введите имя файла: ")
options = input("Опции (строк, символов, пустых_строк, частота_символов): ").split(',')

results = analyze_file(filename, [opt.strip() for opt in options])

if "error" in results:
    print(results["error"])
else:
    for key, value in results.items():
        print(f"{key}: {value}")


        