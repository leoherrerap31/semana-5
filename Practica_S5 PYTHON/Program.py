def ejer1():

    precio = float(input("Ingrese el precio del producto: "))

    codigo = int(input("Ingrese el codigo de descuento (1=Estudiante, 2=Empleado, 3=Cliente frecuente): "))

    if codigo == 1:
        descuento = 0.10  # 10%
    elif codigo == 2:
        descuento = 0.15  # 15%
    elif codigo == 3:
        descuento = 0.20  # 20%
    else:
        print("Codigo no valido, no se aplicara descuento.")
        descuento = 0

    precio_final = precio - (precio * descuento)

    if  precio > 500 and codigo in (1, 2, 3):
        precio_final = precio_final - (precio_final * 0.05)

    print("El precio final es: ",precio_final)

import math

def ejer2():

    nota = int(input("Ingrese una nota (0-20): "))


    if nota < 0 or nota > 20:
        print("Error: La nota debe estar entre 0 y 20.")
    else:
        match nota:
            case n if 0 <= n <= 10:
                print("Desaprobado")
            case n if 11 <= n <= 13:
                print("Regular")
            case n if 14 <= n <= 17:
                print("Bueno")
            case n if 18 <= n <= 20:
                print("Excelente")

    if nota >= 14 and nota % 2 == 0:
        print("Buen trabajo con nota par")

    if nota % 2 != 0 and nota < 11:
        print("Necesita reforzar")

    raiz = math.sqrt(nota)
    cubo = nota ** 3

    print(f"Raiz cuadrada de la nota: {raiz:.1f}")
    print(f"Nota al cubo: {cubo}")

ejer2()

