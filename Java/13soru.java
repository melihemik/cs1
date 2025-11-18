import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner oku = new Scanner(System.in);

        System.out.print("sayı: ");
        int sayi = oku.nextInt();

        if (sayi < 0) {
            sayi = sayi * -1;
            System.out.println("Negatif sayı  mutlak değeri: " + sayi);
        } else {
            System.out.println("Pozitif sayı  mutlak değeri: " + sayi);
        }
    }
}