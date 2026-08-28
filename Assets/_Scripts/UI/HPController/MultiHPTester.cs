// using UnityEngine;

// public class MultiHPTester : MonoBehaviour
// {
//     [Header("Gán danh sách HPController tương ứng với từng đối tượng")]
//     [SerializeField] private HPController[] hpTargets;

//     [Header("Thiết lập")]
//     [SerializeField] private int maxHP = 100;
//     [SerializeField] private int damage = 10;
//     [SerializeField] private int heal = 15;

//     private int selectedIndex = 0;

//     void Start()
//     {
//         for (int i = 0; i < hpTargets.Length; i++)
//         {
//             if (hpTargets[i] != null)
//             {
//                 hpTargets[i].SetMaxHP(maxHP);
//                 Debug.Log($"⚙️ Đã set MaxHP cho đối tượng {i + 1}");
//             }
//             else
//             {
//                 Debug.LogWarning($"❗ Đối tượng HP thứ {i + 1} chưa được gán trong Inspector!");
//             }
//         }

//         Debug.Log($"🟢 Đang điều khiển nhân vật thứ {selectedIndex + 1}");
//     }

//     void Update()
//     {
//         // Chọn nhân vật bằng phím số 1–4
//         if (Input.GetKeyDown(KeyCode.Alpha1)) Select(0);
//         if (Input.GetKeyDown(KeyCode.Alpha2)) Select(1);
//         if (Input.GetKeyDown(KeyCode.Alpha3)) Select(2);
//         if (Input.GetKeyDown(KeyCode.Alpha4)) Select(3);

//         if (CurrentTarget() == null) return;

//         // Giảm máu (←)
//         if (Input.GetKeyDown(KeyCode.LeftArrow))
//         {
//             CurrentTarget().TakeDamage(damage);
//             Debug.Log($"⬅️ Gây {damage} sát thương cho nhân vật {selectedIndex + 1}");
//         }

//         // Tăng máu (→)
//         if (Input.GetKeyDown(KeyCode.RightArrow))
//         {
//             int newHP = CurrentTarget().currentHP + heal;
//             CurrentTarget().SetHP(newHP);
//             Debug.Log($"➡️ Hồi {heal} máu cho nhân vật {selectedIndex + 1} (mới = {newHP})");
//         }

//         // Reset máu (R)
//         if (Input.GetKeyDown(KeyCode.R))
//         {
//             CurrentTarget().SetHP(maxHP);
//             Debug.Log($"🔁 Reset máu về {maxHP} cho nhân vật {selectedIndex + 1}");
//         }
//     }

//     void Select(int index)
//     {
//         if (index >= 0 && index < hpTargets.Length && hpTargets[index] != null)
//         {
//             selectedIndex = index;

//             // Nếu MaxHP chưa được set, thì set luôn
//             if (hpTargets[selectedIndex].maxHP < 0)
//             {
//                 hpTargets[selectedIndex].SetMaxHP(maxHP);
//                 Debug.Log($"🧩 SetMaxHP lần đầu cho nhân vật {selectedIndex + 1}");
//             }

//             Debug.Log($"🎯 Chọn điều khiển nhân vật thứ {selectedIndex + 1}");
//         }
//         else
//         {
//             Debug.LogWarning($"❌ Không thể chọn nhân vật tại index {index + 1} — chưa gán hoặc ngoài phạm vi.");
//         }
//     }

//     HPController CurrentTarget()
//     {
//         if (selectedIndex >= 0 && selectedIndex < hpTargets.Length)
//             return hpTargets[selectedIndex];
//         return null;
//     }
// }
