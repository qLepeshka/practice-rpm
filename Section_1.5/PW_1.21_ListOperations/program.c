#include <stdio.h>
#include <stdlib.h>
#include <string.h>

// Node structure for the linked list
struct Node {
    int data;
    struct Node* next;
};

// Function to create a new node
struct Node* createNode(int data) {
    struct Node* newNode = (struct Node*)malloc(sizeof(struct Node));
    if (newNode == NULL) {
        printf("Memory allocation failed!\n");
        exit(1);
    }
    newNode->data = data;
    newNode->next = NULL;
    return newNode;
}

// Function to add a node at the beginning of the list
void addAtBeginning(struct Node** head, int data) {
    struct Node* newNode = createNode(data);
    newNode->next = *head;
    *head = newNode;
    printf("Added %d at the beginning.\n", data);
}

// Function to add a node at the end of the list
void addAtEnd(struct Node** head, int data) {
    struct Node* newNode = createNode(data);
    
    // If the list is empty, make the new node the head
    if (*head == NULL) {
        *head = newNode;
        printf("Added %d at the end (as first element).\n", data);
        return;
    }
    
    // Traverse to the end of the list
    struct Node* current = *head;
    while (current->next != NULL) {
        current = current->next;
    }
    
    // Add the new node at the end
    current->next = newNode;
    printf("Added %d at the end.\n", data);
}

// Function to delete a node with specific data
int deleteNode(struct Node** head, int data) {
    if (*head == NULL) {
        printf("List is empty, cannot delete.\n");
        return 0;
    }
    
    struct Node* current = *head;
    
    // If the head node contains the data to be deleted
    if (current->data == data) {
        *head = current->next;
        free(current);
        printf("Deleted %d from the list.\n", data);
        return 1;
    }
    
    // Search for the node to be deleted
    struct Node* prev = NULL;
    while (current != NULL && current->data != data) {
        prev = current;
        current = current->next;
    }
    
    // If the data was not found
    if (current == NULL) {
        printf("Element %d not found in the list.\n", data);
        return 0;
    }
    
    // Unlink the node from the list and free memory
    prev->next = current->next;
    free(current);
    printf("Deleted %d from the list.\n", data);
    return 1;
}

// Function to search for an element in the list
int searchElement(struct Node* head, int data) {
    struct Node* current = head;
    int position = 0;
    
    while (current != NULL) {
        if (current->data == data) {
            return position;
        }
        current = current->next;
        position++;
    }
    
    return -1; // Element not found
}

// Function to display the entire list
void displayList(struct Node* head) {
    if (head == NULL) {
        printf("List is empty.\n");
        return;
    }
    
    printf("List: ");
    struct Node* current = head;
    while (current != NULL) {
        printf("%d", current->data);
        if (current->next != NULL) {
            printf(" -> ");
        }
        current = current->next;
    }
    printf(" -> NULL\n");
}

// Function to get the length of the list
int getListLength(struct Node* head) {
    int count = 0;
    struct Node* current = head;
    
    while (current != NULL) {
        count++;
        current = current->next;
    }
    
    return count;
}

// Function to free the entire list
void freeList(struct Node** head) {
    struct Node* current = *head;
    struct Node* next;
    
    while (current != NULL) {
        next = current->next;
        free(current);
        current = next;
    }
    
    *head = NULL;
}

int main() {
    printf("=== Practical Work 1.21: Operations with Lists ===\n\n");
    
    struct Node* head = NULL;  // Initialize an empty list
    
    // Add elements to the list
    printf("--- Adding Elements ---\n");
    addAtBeginning(&head, 10);
    addAtBeginning(&head, 5);
    addAtEnd(&head, 15);
    addAtEnd(&head, 20);
    addAtBeginning(&head, 1);
    
    // Display the list
    printf("\n--- Displaying List ---\n");
    displayList(head);
    
    printf("List length: %d\n\n", getListLength(head));
    
    // Search for elements
    printf("--- Searching Elements ---\n");
    int searchValue = 15;
    int position = searchElement(head, searchValue);
    if (position != -1) {
        printf("Element %d found at position %d.\n", searchValue, position);
    } else {
        printf("Element %d not found in the list.\n", searchValue);
    }
    
    searchValue = 100;
    position = searchElement(head, searchValue);
    if (position != -1) {
        printf("Element %d found at position %d.\n", searchValue, position);
    } else {
        printf("Element %d not found in the list.\n", searchValue);
    }
    
    // Delete elements
    printf("\n--- Deleting Elements ---\n");
    displayList(head);
    deleteNode(&head, 5);   // Delete from middle
    displayList(head);
    
    deleteNode(&head, 1);   // Delete from beginning
    displayList(head);
    
    deleteNode(&head, 20);  // Delete from end
    displayList(head);
    
    deleteNode(&head, 100); // Try to delete non-existent element
    displayList(head);
    
    // Add more elements and test
    printf("\n--- Adding More Elements ---\n");
    addAtEnd(&head, 25);
    addAtBeginning(&head, 3);
    displayList(head);
    
    printf("Final list length: %d\n\n", getListLength(head));
    
    // Final cleanup
    printf("--- Cleaning Up ---\n");
    freeList(&head);
    printf("List freed. Current state: ");
    displayList(head);
    
    printf("\nList operations demonstration completed!\n");
    
    return 0;
}