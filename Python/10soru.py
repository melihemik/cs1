import math 
a = float(input("a değerini giriniz: "))
b = float(input("b değerini giriniz: "))
c = float(input("c değerini giriniz: "))
delta = (b * b) - (4 * a * c)
if delta > 0:
    x1 = (-b + math.sqrt(delta)) / (2 * a)
    x2 = (-b - math.sqrt(delta)) / (2 * a)
    print("iki kök var:", x1, "ve", x2)
elif delta == 0:
    x = -b / (2 * a)
    print("tek kök var:", x)
else:
    print("reel kök yoktur.")