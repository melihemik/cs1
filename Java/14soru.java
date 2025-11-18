import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner oku = new Scanner(System.in);
        System.out.print("x: ");
        int x = oku.nextInt();
        System.out.print("y: ");
        int y = oku.nextInt();
        if (x % y == 0) {System.out.println("bölünüyor");}
        else {System.out.println("bölünmüyor");}
    }
}