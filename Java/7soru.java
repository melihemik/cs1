import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner oku = new Scanner(System.in);
        System.out.print("sayı ");
        int s = oku.nextInt();
        if (s % 3 == 0 && s % 5 == 0) {System.out.println("bölünüyor");}
        else {System.out.println("bölünmüyor");}
    }
}