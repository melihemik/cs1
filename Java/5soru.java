import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner oku = new Scanner(System.in);
        System.out.print("not ");
        int p = oku.nextInt();
        if (p >= 85 && p <= 100) {System.out.println("aşırı iyi");}
        else if (p >= 65 && p <= 84) {System.out.println("iyi");}
        else if (p >= 50 && p <= 64) {System.out.println("orta");}
        else if (p >= 0 && p <= 49) {System.out.println("başarısız");}
        else {System.out.println("0-100 arasi!");}
    }
}