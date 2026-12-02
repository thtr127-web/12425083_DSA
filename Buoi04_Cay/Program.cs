using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buoi04_Cay
{
    class Node
    {
        public int info;
        public Node left;
        public Node right;

        public Node(int value)
        {
            info = value;
            left = null;
            right = null;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("PHẦN 1: MỤC 6.7.2. BÀI TẬP ÁP DỤNG ");
            Console.WriteLine("Cây BST phân nhánh đều (50, 30, 70, 20, 40, 60, 85, 15, 25)");

            Node tree1 = null;
            int[] data1 = { 50, 30, 70, 20, 40, 60, 85, 15, 25 };
            foreach (int x in data1) tree1 = Insert(tree1, x);

            Console.WriteLine("=== Bài 1 (6.7.2): Đếm số nút trên cây nhị phân ===");
            Bai1_672(tree1);

            Console.WriteLine("\n=== Bài 2 (6.7.2): Tính tổng giá trị các nút trên cây nhị ===");
            Bai2_672(tree1);

            Console.WriteLine("\n=== Bài 3 (6.7.2): Hiển thị giá trị các nút trên cây nhị phân ===");
            Bai3_672(tree1);

            Console.WriteLine("\n=== Bài 4 (6.7.2): Hiển thị giá trị các nút có giá trị chẵn ===");
            Bai4_672(tree1);

            Console.WriteLine("\n===Bài 5 (6.7.2): Đếm số nút có giá trị chẵn ===");
            Bai5_672(tree1);

            Console.WriteLine("\n=== Bài 6 (6.7.2): Đếm số con của một nút trên cây nhị phân ===");
            Bai6_672(tree1, 30);
            Bai6_672(tree1, 85);

            Console.WriteLine("\n=== Bài 7 (6.7.2): Hiển thị giá trị các nút trên cây con trái của gốc ===");
            Bai7_672(tree1);

            Console.WriteLine("\n===Bài 8 (6.7.2): Duyệt cây nhị phân theo các thứ tự ===");
            Bai8_672(tree1);

            Console.WriteLine("\n\n");
            Console.WriteLine("PHẦN 2: MỤC 4.3. BÀI TẬP TỰ THỰC HÀNH");
            Console.WriteLine("Cây lệch phải, toàn số lẻ, khuyết nhánh trái (11, 23, 35, 47, 59)\n");

            Node tree2 = null;
            int[] data2 = { 11, 23, 35, 47, 59 };
            foreach (int x in data2) tree2 = Insert(tree2, x);

            Console.WriteLine("=== Bài 3 (4.3): Cài đặt giải thuật đếm số nút trên cây nhị phân ===");
            Bai3_43(tree2);

            Console.WriteLine("\n=== Bài 4 (4.3): Cài đặt thuật toán hiển thị giá trị các nút (NLR, LNR, LRN) ===");
            Bai4_43(tree2);

            Console.WriteLine("\n=== Bài 5(4.3): Cài đặt giải thuật Tính tổng giá trị các nút ===");
            Bai5_43(tree2);

            Console.WriteLine("\n=== Bài 6 (4.3): Cài đặt giải thuật In ra các giá trị chẵn (NLR) ===");
            Bai6_43(tree2);

            Console.WriteLine("\n=== Bài7 (4.3): Cài đặt giải thuật đếm số nút có giá trị chẵn ===");
            Bai7_43(tree2);

            Console.WriteLine("\n=== Bài 8 (4.3): Hiển thị giá trị nằm trên cây con trái của gốc (LNR) ===");
            Bai8_43(tree2);

            Console.ReadKey();
        }

        static void Bai1_672(Node T)
        {
            Console.WriteLine("Tổng số nút trên cây: " + Count(T));
        }

        static void Bai2_672(Node T)
        {
            Console.WriteLine("Tổng giá trị các nút: " + Sum(T));
        }

        static void Bai3_672(Node T)
        {
            Console.Write("Các giá trị trên cây (LNR): ");
            InOrder(T);
            Console.WriteLine();
        }

        static void Bai4_672(Node T)
        {
            Console.Write("Các nút có giá trị chẵn: ");
            PrintEven(T);
            Console.WriteLine();
        }

        static void Bai5_672(Node T)
        {
            Console.WriteLine("Số lượng nút có giá trị chẵn: " + CountEven(T));
        }

        static void Bai6_672(Node T, int val)
        {
            Node node = Search(T, val);
            if (node != null)
            {
                Console.WriteLine("Nút " + val + " có " + CountChildren(node) + " con.");
            }
            else
            {
                Console.WriteLine("Không tìm thấy nút " + val + ".");
            }
        }

        static void Bai7_672(Node T)
        {
            Console.Write("Các nút trên cây con trái của gốc: ");
            PrintLeftSubtree(T);
            Console.WriteLine();
        }

        static void Bai8_672(Node T)
        {
            Console.Write("  - Thứ tự NLR (Pre-order):  ");
            PreOrder(T);
            Console.WriteLine();

            Console.Write("  - Thứ tự LNR (In-order):   ");
            InOrder(T);
            Console.WriteLine();

            Console.Write("  - Thứ tự LRN (Post-order): ");
            PostOrder(T);
            Console.WriteLine();
        }

        static void Bai3_43(Node T)
        {
            Console.WriteLine("Count(T) = " + Count(T));
        }

        static void Bai4_43(Node T)
        {
            Console.Write("  - NLR (Pre-order):  ");
            PreOrder(T);
            Console.WriteLine();

            Console.Write("  - LNR (In-order):   ");
            InOrder(T);
            Console.WriteLine();

            Console.Write("  - LRN (Post-order): ");
            PostOrder(T);
            Console.WriteLine();
        }

        static void Bai5_43(Node T)
        {
            Console.WriteLine("Sum(T) = " + Sum(T));
        }

        static void Bai6_43(Node T)
        {
            Console.Write("PrintEven(T): ");
            if (CountEven(T) == 0)
            {
                Console.Write("(Không có nút chẵn nào)");
            }
            else
            {
                PrintEven(T);
            }
            Console.WriteLine();
        }

        static void Bai7_43(Node T)
        {
            Console.WriteLine("CountEven(T) = " + CountEven(T));
        }

        static void Bai8_43(Node T)
        {
            Console.Write("PrintLeftSubtree(T): ");
            PrintLeftSubtree(T);
            Console.WriteLine();
        }

        static Node Insert(Node T, int x)
        {
            if (T == null)
            {
                return new Node(x);
            }
            if (x < T.info)
            {
                T.left = Insert(T.left, x);
            }
            else if (x > T.info)
            {
                T.right = Insert(T.right, x);
            }
            return T;
        }

        static Node Search(Node T, int x)
        {
            if (T == null || T.info == x)
            {
                return T;
            }
            if (x < T.info)
            {
                return Search(T.left, x);
            }
            return Search(T.right, x);
        }

        static int Count(Node T)
        {
            if (T == null)
            {
                return 0;
            }
            return 1 + Count(T.left) + Count(T.right);
        }

        static long Sum(Node T)
        {
            if (T == null)
            {
                return 0;
            }
            return T.info + Sum(T.left) + Sum(T.right);
        }

        static void PreOrder(Node T)
        {
            if (T != null)
            {
                Console.Write(T.info + " ");
                PreOrder(T.left);
                PreOrder(T.right);
            }
        }

        static void InOrder(Node T)
        {
            if (T != null)
            {
                InOrder(T.left);
                Console.Write(T.info + " ");
                InOrder(T.right);
            }
        }

        static void PostOrder(Node T)
        {
            if (T != null)
            {
                PostOrder(T.left);
                PostOrder(T.right);
                Console.Write(T.info + " ");
            }
        }

        static void PrintEven(Node T)
        {
            if (T != null)
            {
                if (T.info % 2 == 0)
                {
                    Console.Write(T.info + " ");
                }
                PrintEven(T.left);
                PrintEven(T.right);
            }
        }

        static int CountEven(Node T)
        {
            if (T == null)
            {
                return 0;
            }
            int isEven = (T.info % 2 == 0) ? 1 : 0;
            return isEven + CountEven(T.left) + CountEven(T.right);
        }

        static int CountChildren(Node T)
        {
            if (T == null)
            {
                return 0;
            }
            int count = 0;
            if (T.left != null)
            {
                count++;
            }
            if (T.right != null)
            {
                count++;
            }
            return count;
        }

        static void PrintLeftSubtree(Node T)
        {
            if (T == null || T.left == null)
            {
                Console.Write("Cây rỗng hoặc không có cây con trái.");
                return;
            }
            InOrder(T.left);
        }
    }
}
