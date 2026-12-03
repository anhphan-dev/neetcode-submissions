public class Solution {
            public bool IsAnagram(string s, string t)
    {
        if (s.Length != t.Length)
        {
            return false;
        }

        Dictionary<char, int> dict = new Dictionary<char, int>();

        // Bước 1: Đếm ký tự trong s
        foreach (char c in s)
        {
            if (dict.ContainsKey(c))
            {
                // Tăng số lần xuất hiện
                dict[c]++;
            }
            else
            {
                // Thêm ký tự mới
                dict[c] = 1;
            }
        }

        // Bước 2: Kiểm tra ký tự trong t
        foreach (char c in t)
        {
            if (!dict.ContainsKey(c) || dict[c] == 0)
            {
                return false;
            }
            dict[c]--;
        }

        return true;
    }

}
