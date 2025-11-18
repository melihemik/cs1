s = int(input("sıcaklık"))

if s <= 0:
    print("katı")
elif s >= 100:
    print("gaz")
else:
    print("sıvı")