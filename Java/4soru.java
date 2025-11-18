import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner oku = new Scanner(System.in);
        System.out.print("sayi");
        int s = oku.nextInt();
        if (s % 2 == 0) {System.out.println("çift");}
        else {System.out.println("tek");}
    }
}