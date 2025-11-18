import java.util.Scanner;
public class Main {
    public static void main(String[] args) {
        Scanner oku = new Scanner(System.in);
        System.out.print("1sayi ");
        double s1 = oku.nextDouble();
        System.out.print("2sayi ");
        double s2 = oku.nextDouble();
        System.out.print("3sayi ");
        double s3 = oku.nextDouble();
        double o = (s1 + s2 + s3) / 3;
        System.out.println(o);
    }
}