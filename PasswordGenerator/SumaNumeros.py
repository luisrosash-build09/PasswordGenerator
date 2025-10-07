#añade una funcion que sume dos numeros y devuelva el resultado

def sumar(a, b):
    return a + b

#añade una funcion que reste dos numeros y devuelva el resultado
def restar(a, b):
    return a - b    



#añade una funcion que multiplique dos numeros y devuelva el resultado  
def multiplicar(a, b):
    return a * b

#añade una funcion que divida dos numeros y devuelva el resultado
def dividir(a, b):
    if b != 0:
        return a / b
    else:
        return "Error: División por cero no es permitida."

#agreda el codigo para que pida al usaurios dos numeros. Luego que se usen esos numeros para llamar las funciones aqui descritas
num1 = float(input("Ingrese el primer número: "))
num2 = float(input("Ingrese el segundo número: "))

print("Suma:", sumar(num1, num2))
print("Resta:", restar(num1, num2))
print("Multiplicación:", multiplicar(num1, num2))
print("División:", dividir(num1, num2))

#agrega etiquetas a los resultados para mostrar que operacion es cada resultado
print(f"[SUMA] Suma: {sumar(num1, num2)}")  
print(f"[RESTA] Resta: {restar(num1, num2)}")
print(f"[MULTIPLICACION] Multiplicación: {multiplicar(num1, num2)}")
print(f"[DIVISION] División: {dividir(num1, num2)}")