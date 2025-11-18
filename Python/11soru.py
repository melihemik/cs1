s = int(input("saat: "))
u = float(input("saatlik ucret: "))
if s >= 40:
    t = (s * 2) * u
else:
    t = s * u
print("tutar:", t)