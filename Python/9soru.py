maas = float(input("maas "))
cocuk = int(input("cocuk sayisi "))
ek_ucret = 0
if cocuk == 1:
    ek_ucret = maas * 0.05
elif cocuk == 2:
    ek_ucret = maas * 0.10
elif cocuk >= 3:
    ek_ucret = maas * 0.15
else:
    ek_ucret = 0
toplam_maas = maas + ek_ucret
print("maaş:", toplam_maas)