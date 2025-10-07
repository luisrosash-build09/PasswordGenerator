# suma_dos_numeros.py

def sumar(a, b):
    return a + b

if __name__ == "__main__":
    num1 = float(input("Ingrese el primer número: "))
    num2 = float(input("Ingrese el segundo número: "))
    resultado = sumar(num1, num2)
    print(f"La suma es: {resultado}")

    def es_par_o_impar(numero):
        if numero % 2 == 0:
            print(f"El número {numero} es par.")
        else:
            print(f"El número {numero} es impar.")

    es_par_o_impar(resultado)