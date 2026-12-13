public class Solution {
    public bool CanFinish(int numCourses, int[][] prerequisites) {
        if(numCourses <=0 || prerequisites == null) return false;
        if(numCourses ==0) return true;
        
        Dictionary<int,List<int>> d = new Dictionary<int,List<int>>();

        int res =0;
        int[] state = new int[numCourses];

        foreach(var item in prerequisites){
            int course = item[0];
            int pre = item[1];

            state[course] ++;

            if(!d.TryGetValue(pre, out List<int> courses)){
                courses = new List<int>();
                d[pre] = courses;
            }
            courses.Add(course);
        }

        Queue<int> q = new Queue<int>();

        for(int i=0;i<numCourses;i++){
            if(state[i]==0){
                q.Enqueue(i);
            }
        }

        while(q.Count > 0){
            int curr = q.Dequeue();
            res++;
            
            if(d.TryGetValue(curr, out List<int> courses)){
                foreach(int i in courses){
                    state[i] --;

                    if(state[i] ==0){
                        q.Enqueue(i);
                    }
                }
            }
        }

        return res == numCourses;
    }


}
