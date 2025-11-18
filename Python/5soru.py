p = int(input("not "))
if 85 <= p <= 100:
    print("aşırı iyi")
elif 65 <= p <= 84:
    print("iyi")
elif 50 <= p <= 64:
    print("orta")
elif 0 <= p <= 49:
    print("başarısız")
else:
    print("0-100 arası")