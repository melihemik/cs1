import java.util.Scanner;
public class Main {
    public static void main(String[] args) {
        Scanner oku = new Scanner(System.in);
        System.out.print("sıcaklık ");
        int s = oku.nextInt();
        if (s <= 0) {
            System.out.println("katı");
        } else if (s >= 100) {
            System.out.println("sıvı");
        } else {
            System.out.println("gaz");
        }
    }
}