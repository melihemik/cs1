import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner oku = new Scanner(System.in);

        System.out.print("a değerini giriniz: ");
        double a = oku.nextDouble();

        System.out.print("b değerini giriniz: ");
        double b = oku.nextDouble();

        System.out.print("c değerini giriniz: ");
        double c = oku.nextDouble();

        double delta = (b * b) - (4 * a * c);

        if (delta > 0) {
            double x1 = (-b + Math.sqrt(delta)) / (2 * a);
            double x2 = (-b - Math.sqrt(delta)) / (2 * a);
            System.out.println("iki kök var: " + x1 + " ve " + x2);
        } else if (delta == 0) {
            double x = -b / (2 * a);
            System.out.println("tek kök var: " + x);
        } else {System.out.println("reel kök yoktur.");}
    }
}