import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner oku = new Scanner(System.in);
        IO.print("saat: ");
        int s = oku.nextInt();
        IO.print("saatlik ücret: ");
        double u = oku.nextDouble();
        double t;
        if (s >= 40) {t = (s * 2) * u;}
        else {t = s * u;}
        IO.println("tutar: " + t);
    }
}