import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner oku = new Scanner(System.in);
        System.out.print("fiyat");
        double f = oku.nextDouble();
        double t = f * 1.18;
        System.out.println(t);
    }
}