// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("HE5OXv+w+qUUZPNkLH/CnvQe5xXYhzXw5DEhydXoV83ovW7lf7xG8GE0xWdM3A5zqVwba4qVyQ0koRCP4VPQ8+Hc19j7V5lXJtzQ0NDU0dJT0N7R4VPQ29NT0NDRWjv3ZTNpbM4eL/I0y8W3adrw+pg/5jk4es3BxjHPBXpuUn56w1/9Trpisq2m5tSP8JjbnncWuQ/8Us7sXuWb9ObJOcsAw31iyqAqIIf2JxRiZIcUgQdfD1m80xn3b4VgSCp6ybReNlZu04s6GGj4gYzI2mRWtNJeKHhLBs/JLSyI/pZLMImDF8YIETv93GAAzrXR4e8gO8I99LkoJ5rIJgFYXTETV9hLQZordjLXBJnqcl34vqT7Uayw8VsWfYY8iSBvytPS0NHQ");
        private static int[] order = new int[] { 11,13,4,11,13,7,11,9,8,9,11,13,13,13,14 };
        private static int key = 209;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
