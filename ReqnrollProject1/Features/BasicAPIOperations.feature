Feature: BasicAPIOperations

Covers basic API operations

@smoke
Scenario: GetProduct
	Given I perform a Get operation of "/Product/GetProductById/{id}"
	|   ProductId |
	|      1      |  
	Then I should get product name as "Keyboard"

@smoke
Scenario: ProductByIdAndName
	Given I executed Get operation of "/Product/GetProductByIdAndName"
    | ProductId | Name |
    | 2          | Monitor |


	Then I should get product name as "Monitor" im response