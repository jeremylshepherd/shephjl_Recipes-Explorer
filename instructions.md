Instructions
Develop a .NET MAUI mobile application with two pages for browsing and viewing recipes. The first page lists recipes with a thumbnail image and title. The second page shows full details for the selected recipe. The application must use CollectionView for the list and stack-based navigation for moving between pages.

A stir fry dish

### Requirements
1. Recipes Page (Main Page)
    - Display at least 5 recipes in a single list.
    - Each recipe item shows only:
    - Thumbnail image of the dish
    - Recipe title
    - Use CollectionView to render the list.
    - Tapping an item should navigate to the Recipe Details Page with the selected recipe’s data.

2. Recipe Details Page
    - Show a full-size image of the selected recipe at the top.
    - Display complete details:
    - Title
    - Category/Cuisine (e.g., Breakfast, Dessert, Italian, etc.)
    - Prep Time (e.g., “25 minutes”)
    - Ingredients (a short list)
    - Instructions (a short paragraph or numbered steps)
    - Description (1–2 sentences)
    - Include a Back button to return to the Recipes Page.

3. Navigation
    - Use stack-based navigation to move between pages.
    - Ensure the user can navigate back from the details page to the list.
4. Recipe Details Page
    - Each recipe must have an associated image.

#### Note, you may either:
- Use royalty-free images from the internet (ensure there is no copyright violation, e.g., Unsplash, Pexels, Pixabay)
- Use an AI image generation tool to create unique food pictures.

### Submission Instructions
- Push your project to your Github (or Azure Repos) account.
- Submit the Github (or Azure Repos) link in your submission.
- Ensure your repositories are public, or add your instructor and TA as team members to your project repository.
- Submit a PDF document with screenshots of both Windows, Android or iOS emulator capturing both pages and displaying the captured data.

### Rubric
Module 6 Assignment (This criterion is linked to a Learning Outcome)

|Criteria| |Ratings| | | |Pts|
|---|---|---|---|---|---|---|
Recipes Page Implementation|**40 pts**<br> Excellent Displays at least 5 items with images and names using CollectionView.|**30 pts**<br> Good Displays items with minor display issues.|**15 pts**<br>  Needs Improvement Items displayed incorrectly.|**0 pts**<br> Incomplete Page missing or does not function.|**40 pts**|
|Recipe Details Page| **20 pts**<br> Excellent Displays all required item details properly.|**15 pts**<br> Good Displays most details correctly but has minor formatting issues.|**10 pts**<br> Needs Improvement Missing key details or improperly formatted information.|**0 pts**<br> Incomplete Page missing or does not function.|**20 pts**|
Overall Navigation Flow|**10 pts**<br> Excellent Stack-based navigation is implemented correctly, allowing smooth transitions between pages.|**5 pts**<br> Good Navigation works but has minor issues (e.g., no back button).|**0 pts**<br> Incomplete Navigation is missing or non-functional.| |**10 pts**|
|UI & User Experience|**20 pts**<br> Excellent UI is clean, well-structured, and visually appealing. Images and text are well-aligned.|**10 pts**<br> Good UI is mostly clear but could be improved (e.g., minor layout misalignment, inconsistent styling).|**0 pts**<br> Incomplete Poor or missing UI design, making the app difficult to use.| |**20 pts**|
|Emulator screen displaying the layout|**10 pts**<br> Full marks Windows, Android or iOS emulator display the layout|**0 pts**<br> No marks No emulator displays the layout| | |**10 pts**|
| | | | |**Total Points: 100**|