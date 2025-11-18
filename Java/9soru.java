import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner oku = new Scanner(System.in);
        System.out.print("maaş");
        double maas = oku.nextDouble();
        System.out.print("çocuk sayısı");
        int cocuk = oku.nextInt();
        double ekUcret = 0;
        if (cocuk == 1) {ekUcret = maas * 0.05;}
        else if (cocuk == 2) {ekUcret = maas * 0.10;}
        else if (cocuk >= 3) {ekUcret = maas * 0.15;}
        double toplamMaas = maas + ekUcret;
        System.out.println("maaş " + toplamMaas);
    }
}