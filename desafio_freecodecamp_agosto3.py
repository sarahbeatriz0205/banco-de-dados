# Desafio freeCodeCamp - 3 de agosto

def get_emoji_phrase(s):
    unicode = []
    for c in s:
        unicode.append(hex(ord(c)))
    
    emojis = {
        "baby": "0x1f476",
        "cat": "0x1f431",
        "dog": "0x1f415",
        "fish": "0x1f41f",
        "hot": "0x1f975",
        "ice": "0x1f9ca",
        "rock": "0x1faa8",
        "shark": "0x1f988",
        "soup": "0x1f372",
        "star": "0x2b50",
    }

    s = ""

    for u in unicode:
        for palavra, codigo in emojis.items():
            if u == codigo:
                s += palavra + " "
        if u not in emojis.values():
            return f"Erro! Um dos emojis não existe na base de dados"

    return s

s = "🥵🧊⭐" # se quiser testar outros emojis, insira nessa variável
print(get_emoji_phrase(s))