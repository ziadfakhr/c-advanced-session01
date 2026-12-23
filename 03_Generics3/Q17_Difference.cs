/*
Q17 - Difference between covariance and contravariance:

Covariance uses the out keyword. It allows a generic type to use a more
derived type where a less derived type is expected. Example: IProducer<Dog>
can be used as IProducer<Animal>.

Contravariance uses the in keyword. It allows a generic type to use a less
derived type where a more derived type is expected. Example: IConsumer<Animal>
can be used as IConsumer<Dog>.
*/
