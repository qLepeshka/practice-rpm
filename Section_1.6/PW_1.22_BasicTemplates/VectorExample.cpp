#include <iostream>
#include <vector>
#include <stdexcept>

// Template class similar to std::vector<T>
template<typename T>
class SimpleVector {
private:
    T* data;           // Pointer to the dynamically allocated array
    size_t capacity;   // Maximum number of elements that can be stored
    size_t size;       // Current number of elements stored

public:
    // Constructor
    explicit SimpleVector(size_t initial_capacity = 10) 
        : size(0), capacity(initial_capacity) {
        data = new T[capacity];
    }

    // Destructor
    ~SimpleVector() {
        delete[] data;
    }

    // Copy constructor
    SimpleVector(const SimpleVector& other) 
        : size(other.size), capacity(other.capacity) {
        data = new T[capacity];
        for (size_t i = 0; i < size; ++i) {
            data[i] = other.data[i];
        }
    }

    // Assignment operator
    SimpleVector& operator=(const SimpleVector& other) {
        if (this != &other) {  // Self-assignment check
            delete[] data;      // Free old memory
            
            size = other.size;
            capacity = other.capacity;
            data = new T[capacity];
            for (size_t i = 0; i < size; ++i) {
                data[i] = other.data[i];
            }
        }
        return *this;
    }

    // Move constructor (C++11 feature)
    SimpleVector(SimpleVector&& other) noexcept
        : data(other.data), size(other.size), capacity(other.capacity) {
        other.data = nullptr;
        other.size = 0;
        other.capacity = 0;
    }

    // Move assignment operator (C++11 feature)
    SimpleVector& operator=(SimpleVector&& other) noexcept {
        if (this != &other) {
            delete[] data;          // Free old memory
            
            data = other.data;
            size = other.size;
            capacity = other.capacity;
            
            other.data = nullptr;
            other.size = 0;
            other.capacity = 0;
        }
        return *this;
    }

    // Method to add an element to the end
    void push_back(const T& value) {
        if (size >= capacity) {
            resize();
        }
        data[size++] = value;
    }

    // Method to add an element using move semantics
    void push_back(T&& value) {
        if (size >= capacity) {
            resize();
        }
        data[size++] = std::move(value);
    }

    // Method to remove the last element
    void pop_back() {
        if (size > 0) {
            --size;
        }
    }

    // Method to access an element by index
    T& operator[](size_t index) {
        if (index >= size) {
            throw std::out_of_range("Index out of bounds");
        }
        return data[index];
    }

    // Const version of subscript operator
    const T& operator[](size_t index) const {
        if (index >= size) {
            throw std::out_of_range("Index out of bounds");
        }
        return data[index];
    }

    // Method to get the current size
    size_t getSize() const {
        return size;
    }

    // Method to get the current capacity
    size_t getCapacity() const {
        return capacity;
    }

    // Method to check if the vector is empty
    bool empty() const {
        return size == 0;
    }

    // Method to clear the vector
    void clear() {
        size = 0;
    }

    // Method to reserve capacity
    void reserve(size_t new_capacity) {
        if (new_capacity > capacity) {
            T* new_data = new T[new_capacity];
            for (size_t i = 0; i < size; ++i) {
                new_data[i] = std::move(data[i]);
            }
            delete[] data;
            data = new_data;
            capacity = new_capacity;
        }
    }

    // Iterator support
    T* begin() { return data; }
    T* end() { return data + size; }
    const T* begin() const { return data; }
    const T* end() const { return data + size; }

private:
    // Helper method to resize the internal array when needed
    void resize() {
        capacity *= 2;
        T* new_data = new T[capacity];
        for (size_t i = 0; i < size; ++i) {
            new_data[i] = std::move(data[i]);
        }
        delete[] data;
        data = new_data;
    }
};

// Template class FIFO (First In, First Out) queue
template<typename T, size_t MAX_SIZE>
class FIFO {
private:
    T buffer[MAX_SIZE];
    size_t head;
    size_t tail;
    size_t count;

public:
    FIFO() : head(0), tail(0), count(0) {}

    // Add an element to the back of the queue
    bool enqueue(const T& item) {
        if (count >= MAX_SIZE) {
            std::cout << "Queue is full!" << std::endl;
            return false;
        }
        buffer[tail] = item;
        tail = (tail + 1) % MAX_SIZE;
        ++count;
        return true;
    }

    // Remove an element from the front of the queue
    bool dequeue(T& item) {
        if (count <= 0) {
            std::cout << "Queue is empty!" << std::endl;
            return false;
        }
        item = buffer[head];
        head = (head + 1) % MAX_SIZE;
        --count;
        return true;
    }

    // Get the front element without removing it
    bool peek(T& item) const {
        if (count <= 0) {
            std::cout << "Queue is empty!" << std::endl;
            return false;
        }
        item = buffer[head];
        return true;
    }

    // Get the number of elements in the queue
    size_t size() const {
        return count;
    }

    // Check if the queue is empty
    bool isEmpty() const {
        return count == 0;
    }

    // Check if the queue is full
    bool isFull() const {
        return count >= MAX_SIZE;
    }
};

int main() {
    std::cout << "=== Practical Work 1.22: Using Basic Templates ===" << std::endl;
    std::cout << std::endl;

    // Demonstrate SimpleVector template
    std::cout << "--- SimpleVector Template ---" << std::endl;
    
    // Vector of integers
    SimpleVector<int> intVec;
    std::cout << "Created SimpleVector<int>" << std::endl;
    std::cout << "Initial size: " << intVec.getSize() << ", capacity: " << intVec.getCapacity() << std::endl;
    
    // Add some integers
    for (int i = 1; i <= 5; ++i) {
        intVec.push_back(i * 10);
        std::cout << "Added " << i * 10 << ", size: " << intVec.getSize() << ", capacity: " << intVec.getCapacity() << std::endl;
    }
    
    // Access elements
    std::cout << "\nAccessing elements: ";
    for (size_t i = 0; i < intVec.getSize(); ++i) {
        std::cout << intVec[i] << " ";
    }
    std::cout << std::endl;
    
    // Iterate using iterators
    std::cout << "Iterating with iterators: ";
    for (auto it = intVec.begin(); it != intVec.end(); ++it) {
        std::cout << *it << " ";
    }
    std::cout << std::endl;
    
    // Vector of strings
    std::cout << "\nCreating SimpleVector<std::string>" << std::endl;
    SimpleVector<std::string> stringVec;
    stringVec.push_back("Hello");
    stringVec.push_back("Template");
    stringVec.push_back("World");
    
    std::cout << "String vector contents: ";
    for (size_t i = 0; i < stringVec.getSize(); ++i) {
        std::cout << stringVec[i] << " ";
    }
    std::cout << std::endl;
    
    std::cout << std::endl;
    
    // Demonstrate FIFO template
    std::cout << "--- FIFO Template ---" << std::endl;
    
    FIFO<int, 5> intFIFO;
    std::cout << "Created FIFO<int, 5>" << std::endl;
    
    // Enqueue some integers
    std::cout << "\nEnqueuing elements:" << std::endl;
    for (int i = 1; i <= 6; ++i) {  // Try to add 6 elements to a queue of size 5
        if (intFIFO.enqueue(i * 100)) {
            std::cout << "Enqueued " << i * 100 << ", queue size: " << intFIFO.size() << std::endl;
        }
    }
    
    // Dequeue elements
    std::cout << "\nDequeuing elements:" << std::endl;
    int dequeuedItem;
    while (!intFIFO.isEmpty()) {
        if (intFIFO.dequeue(dequeuedItem)) {
            std::cout << "Dequeued " << dequeuedItem << ", queue size: " << intFIFO.size() << std::endl;
        }
    }
    
    // Demonstrate with strings
    std::cout << "\nCreating FIFO<std::string, 3>" << std::endl;
    FIFO<std::string, 3> stringFIFO;
    
    stringFIFO.enqueue("First");
    stringFIFO.enqueue("Second");
    stringFIFO.enqueue("Third");
    
    std::cout << "Queue is full: " << stringFIFO.isFull() << std::endl;
    
    std::string peekedItem;
    if (stringFIFO.peek(peekedItem)) {
        std::cout << "Front element (without removing): " << peekedItem << std::endl;
    }
    
    // Dequeue all
    std::cout << "\nDequeuing all elements:" << std::endl;
    std::string item;
    while (stringFIFO.dequeue(item)) {
        std::cout << "Dequeued: " << item << std::endl;
    }
    
    std::cout << std::endl;
    std::cout << "Basic templates demonstration completed!" << std::endl;
    
    return 0;
}