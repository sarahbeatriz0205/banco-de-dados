print("==== Cálculo de estimativa do Índice de Rendimento Acadêmico (I.R.A) ====")
print()

disciplinas_ch = {}
disciplinas_notas = {}

def calculo_ira(disciplinas_ch: dict, disciplinas_notas: dict):
    primeiro_passo_list = []
    for ch in disciplinas_ch:
            if ch in disciplinas_notas:
                primeiro_passo_list.append(disciplinas_ch[ch] * disciplinas_notas[ch])
            else:
                return None
                
    notas_ponderadas = sum(primeiro_passo_list)
    ch_somatorio = sum(disciplinas_ch.values())
        
    resultado = notas_ponderadas/ch_somatorio
    return resultado

# não foi eu quem fez essa validação 
def avaliar_ira(ira: float, area_curso: str):
    area_curso = area_curso.strip().title()
    
    if area_curso == "Linguistica":
        area_curso = "Linguência" if area_curso == "Linguistica" else "Linguística"
        area_curso = "Linguística"

    if ira < 0.0 or ira > 100.0:
        return "Erro: O IRA deve ser um valor contido entre 0.00 e 100.00."

    areas_validas = [
        "Exatas", "Humanas", "Engenharias", "Linguística", 
        "Ciências Sociais Aplicadas", "Ciências Da Saúde", 
        "Ciências Biológicas", "Ciências Agrárias", "Multidisciplinar"
    ]
    if area_curso not in areas_validas:
        return "Erro: Área do curso não reconhecida. Use uma das opções da tabela oficial."

    if area_curso == "Exatas":
        if ira <= 65:
            return "Seu IRA não está bom... Busque melhorar."
        elif ira >= 80:
            return "Parabéns! Você está indo muito bem! Continue assim nos próximos semestres"
        else:
            return "Seu IRA está na média regular. Continue firme para subir suas notas!"

    elif area_curso == "Humanas":
        if ira <= 70:
            return "Seu IRA está na média regular, mas dá pra melhorar..."
        else:
            return "Boa! IRA incrível!"

    elif area_curso == "Engenharias":
        if ira <= 60:
            return "Seu IRA não está bom... Busque melhorar."
        elif ira >= 70:
            return "Parabéns! Você está indo muito bem! Continue assim nos próximos semestres"
        else:
            return "Seu IRA está na média regular. Continue firme para subir suas notas!"

    elif area_curso == "Linguística":
        if ira <= 70:
            return "Seu IRA não está bom... Busque melhorar."
        elif ira >= 80:
            return "Parabéns! Você está indo muito bem! Continue assim nos próximos semestres"
        else:
            return "Seu IRA está na média regular. Continue firme para subir suas notas!"

    elif area_curso == "Ciências Sociais Aplicadas":
        if ira <= 70:
            return "Seu IRA não está bom... Busque melhorar."
        elif ira >= 80:
            return "Parabéns! Você está indo muito bem! Continue assim nos próximos semestres"
        else:
            return "Seu IRA está na média regular. Continue firme para subir suas notas!"

    elif area_curso == "Ciências Da Saúde":
        if ira <= 73:
            return "Seu IRA não está bom... Busque melhorar."
        elif ira >= 83:
            return "Parabéns! Você está indo muito bem! Continue assim nos próximos semestres"
        else:
            return "Seu IRA está na média regular. Continue firme para subir suas notas!"

    elif area_curso == "Ciências Biológicas":
        if ira <= 70:
            return "Seu IRA não está bom... Busque melhorar."
        elif ira >= 80:
            return "Parabéns! Você está indo muito bem! Continue assim nos próximos semestres"
        else:
            return "Seu IRA está na média regular. Continue firme para subir suas notas!"

    elif area_curso == "Ciências Agrárias":
        if ira <= 68:
            return "Seu IRA não está bom... Busque melhorar."
        elif ira >= 78:
            return "Parabéns! Você está indo muito bem! Continue assim nos próximos semestres"
        else:
            return "Seu IRA está na média regular. Continue firme para subir suas notas!"

    elif area_curso == "Multidisciplinar":
        if ira <= 70:
            return "Seu IRA não está bom... Busque melhorar."
        elif ira >= 80:
            return "Parabéns! Você está indo muito bem! Continue assim nos próximos semestres"
        else:
            return "Seu IRA está na média regular. Continue firme para subir suas notas!"

id = 0

while True:
    print(
    "=======================================================================\n"
    "|      ( PARA A PRÓXIMA PERGUNTA, VALEM APENAS AS OPÇÕES ABAIXO )     |\n"
    "=======================================================================\n"
    "| 1. Exatas                        | 6. Ciências da Saúde             |\n"
    "| 2. Humanas                       | 7. Ciências Biológicas           |\n"
    "| 3. Linguística                   | 8. Ciências Agrárias             |\n"
    "| 4. Ciências Sociais Aplicadas    | 9. Multidisciplinar              |\n"
    "| 5. Engenharias                   |                                  |\n"
    "======================================================================="
    )
    area = input("Seu curso é de qual área? ")
    print()
    num_disciplinas = int(input("Insira a quantidade de disciplinas cursadas nesse semestre: "))
    print()
    for i in range(0, num_disciplinas):
        ch = int(input("Insira a carga horária da disciplina: "))
        nota = int(input("Insira a nota que você conseguiu nessa disciplina: "))
        
        disciplinas_ch[id] = ch
        disciplinas_notas[id] = nota
        
        id += 1
      
    break

print("\n")
ira = calculo_ira(disciplinas_ch, disciplinas_notas) 
av = avaliar_ira(ira, area)

print(f"Seu IRA é aproximadamente: {ira:.2f}. {av}")
