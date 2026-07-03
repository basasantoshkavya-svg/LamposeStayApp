using Microsoft.AspNetCore.Components;

namespace Partner_app.CustomComponents
{
    public partial class SsPagination<TItem>
    {
        [Parameter]
        public List<TItem> Items { get; set; }

        [Parameter]
        public int PageSize { get; set; } = 10;

        [Parameter]
        public EventCallback<int> OnPageChange { get; set; }

        [Parameter]
        public EventCallback<int> OnPageSizeChange { get; set; }

        private int currentPageIndex = 0;

        private List<PageSizeOption> pageSizeOptions = new List<PageSizeOption>
        {
            new PageSizeOption { Value = 5, Label = "5" },
            new PageSizeOption { Value = 10, Label = "10" },
            new PageSizeOption { Value = 25, Label = "25" },
            new PageSizeOption { Value = 50, Label = "50" },
            new PageSizeOption { Value = 100, Label = "100" },
            new PageSizeOption { Value = -1, Label = "All" }
        };

        private class PageSizeOption
        {
            public int Value { get; set; }
            public string Label { get; set; }
        }

        private int CurrentPageNo()
        {
            return currentPageIndex + 1;
        }

        private int PreviousPageNo()
        {
            return CurrentPageNo() - 1;
        }

        private int NextPageNo()
        {
            return CurrentPageNo() + 1;
        }

        private bool IsFirstPage()
        {
            return currentPageIndex == 0;
        }

        private bool IsLastPage()
        {
            if (PageSize == -1) // All items case
                return true;

            return (currentPageIndex + 1) * PageSize >= Items.Count;
        }

        private void GoToFirstPage()
        {
            currentPageIndex = 0;
            OnPageChange.InvokeAsync(currentPageIndex);
        }

        private void GoToPreviousPage()
        {
            if (!IsFirstPage())
            {
                currentPageIndex--;
                OnPageChange.InvokeAsync(currentPageIndex);
            }
        }

        private void GoToNextPage()
        {
            if (!IsLastPage())
            {
                currentPageIndex++;
                OnPageChange.InvokeAsync(currentPageIndex);
            }
        }

        private void GoToLastPage()
        {
            currentPageIndex = TotalPages() - 1;
            OnPageChange.InvokeAsync(currentPageIndex);
        }

        private int TotalPages()
        {
            if (PageSize <= 0) // All items case
                return 1;

            return (int)Math.Ceiling((double)Items.Count / PageSize);
        }

        private async Task OnPageSizeSelected(ChangeEventArgs e)
        {
            if (int.TryParse(e.Value.ToString(), out int newPageSize))
            {
                currentPageIndex = 0; // Reset to first page when changing page size
                PageSize = newPageSize; // Update the local PageSize property too
                await OnPageSizeChange.InvokeAsync(newPageSize);
            }
        }

        // Helper method to get effective page size (actual number for display)
        private int GetEffectivePageSize()
        {
            return PageSize <= 0 ? Items.Count : PageSize;
        }
    }
}