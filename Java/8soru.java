import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner oku = new Scanner(System.in);
        System.out.print("santigrat ");
        double c = oku.nextDouble();
        double f = (c * 1.8) + 32;
        System.out.println(f);
    }
}