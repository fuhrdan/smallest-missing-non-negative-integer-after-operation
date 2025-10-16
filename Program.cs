//*****************************************************************************
//** 2598. Smallest Missing Non-negative Integer After Operations   leetcode **
//*****************************************************************************
//** From scattered numbers, mods align,                                     **
//** Each value grouped in tidy line.                                        **
//** We spend each count until one’s gone                                    **
//** The missing mark, our count, is drawn.                                  **
//*****************************************************************************

int findSmallestInteger(int* nums, int numsSize, int value) {
    int cnt[value];
    memset(cnt, 0, sizeof(cnt));

    for(int i = 0; i < numsSize; i++)
    {
        int x = nums[i];
        int mod = (x % value + value) % value;
        cnt[mod]++;
    }

    for(int j = 0;; j++)
    {
        int mod = j % value;
        if(cnt[mod] == 0)
        {
            return j;
        }
        cnt[mod]--;
    }

    return -1;
}